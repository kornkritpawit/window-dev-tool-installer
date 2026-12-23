namespace DevToolInstaller.Installers;

public class PythonInstaller : IInstaller
{
    // winget installs the newest 3.14.x; the direct download is only the fallback
    private const string WingetPackageId = "Python.Python.3.14";
    private const string DownloadUrl = "https://www.python.org/ftp/python/3.14.11/python-3.14.11-amd64.exe";
    private const string InstallerFileName = "python-installer.exe";

    // Install for all users with pip and add to PATH
    private const string InstallArguments = "/quiet InstallAllUsers=1 PrependPath=1 Include_test=0";

    public string Name => "Python";
    public DevelopmentCategory Category => DevelopmentCategory.Python;
    public string Description => "Python programming language interpreter and standard library";
    public List<string> Dependencies => new();

    public async Task<bool> IsInstalledAsync()
    {
        // Run it instead of checking for the file: Windows ships a python.exe alias
        // that only opens the Microsoft Store, and it exits with an error.
        var version = await ProcessHelper.GetCommandOutput("python", "--version");
        return version != null && version.StartsWith("Python 3");
    }

    public async Task<bool> InstallAsync(IProgressReporter? progressReporter = null, CancellationToken cancellationToken = default)
    {
        progressReporter?.ReportStatus("Installing Python...");

        var tempPath = Path.GetTempPath();
        var installerPath = Path.Combine(tempPath, InstallerFileName);

        try
        {
            if (await ProcessHelper.FindExecutableInPathAsync("winget"))
            {
                progressReporter?.ReportStatus("Installing Python via winget...");
                progressReporter?.ReportProgress(10);
                var output = await ProcessHelper.GetCommandOutput("winget",
                    $"install --id={WingetPackageId} -e --source=winget --accept-source-agreements --accept-package-agreements --force --override \"{InstallArguments}\"");

                if (output != null)
                {
                    ProcessHelper.RefreshEnvironmentVariables();
                    progressReporter?.ReportProgress(100);
                    progressReporter?.ReportSuccess("Python installation completed successfully!");
                    return true;
                }

                progressReporter?.ReportWarning("Python installation failed via winget, trying direct download...");
            }

            progressReporter?.ReportStatus("Downloading Python installer...");
            progressReporter?.ReportProgress(20);
            await DownloadManager.DownloadFileAsync(DownloadUrl, installerPath, Name, progressReporter, cancellationToken);

            progressReporter?.ReportStatus("Running Python installer...");
            progressReporter?.ReportProgress(50);
            var success = ProcessHelper.ExecuteInstaller(installerPath, InstallArguments);

            progressReporter?.ReportStatus("Cleaning up...");
            progressReporter?.ReportProgress(90);
            if (File.Exists(installerPath))
            {
                File.Delete(installerPath);
            }

            if (success)
            {
                ProcessHelper.RefreshEnvironmentVariables();
                progressReporter?.ReportProgress(100);
                progressReporter?.ReportSuccess("Python installation completed successfully!");
                return true;
            }
            else
            {
                progressReporter?.ReportError("Python installation failed");
                return false;
            }
        }
        catch (Exception ex)
        {
            progressReporter?.ReportError($"Failed to install Python: {ex.Message}");
            return false;
        }
    }
}