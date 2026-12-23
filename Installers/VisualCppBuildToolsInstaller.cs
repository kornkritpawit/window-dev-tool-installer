namespace DevToolInstaller.Installers;

public class VisualCppBuildToolsInstaller : IInstaller
{
    private const string DownloadUrl = "https://aka.ms/vs/stable/vs_buildtools.exe";
    private const string InstallerFileName = "vs_buildtools.exe";

    public string Name => "Visual C++ Build Tools";
    public DevelopmentCategory Category => DevelopmentCategory.Python;
    public string Description => "Microsoft Visual C++ Build Tools for compiling Python packages";
    public List<string> Dependencies => new();

    public async Task<bool> IsInstalledAsync()
    {
        // vswhere ships with every Visual Studio installer and finds the C++ tools in any version or edition
        var vswhere = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            "Microsoft Visual Studio", "Installer", "vswhere.exe");

        var output = await ProcessHelper.GetCommandOutput(vswhere,
            "-products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath");
        return !string.IsNullOrWhiteSpace(output);
    }

    public async Task<bool> InstallAsync(IProgressReporter? progressReporter = null, CancellationToken cancellationToken = default)
    {
        progressReporter?.ReportStatus("Installing Visual C++ Build Tools...");

        var tempPath = Path.GetTempPath();
        var installerPath = Path.Combine(tempPath, InstallerFileName);

        try
        {
            progressReporter?.ReportStatus("Downloading Visual C++ Build Tools installer...");
            progressReporter?.ReportProgress(10);
            await DownloadManager.DownloadFileAsync(DownloadUrl, installerPath, Name, progressReporter, cancellationToken);

            progressReporter?.ReportStatus("Running Visual C++ Build Tools installer...");
            progressReporter?.ReportProgress(30);
            // Install C++ build tools workload with default components
            var arguments = "--quiet --wait --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended";
            var success = ProcessHelper.ExecuteInstaller(installerPath, arguments);

            progressReporter?.ReportStatus("Cleaning up...");
            progressReporter?.ReportProgress(90);
            if (File.Exists(installerPath))
            {
                File.Delete(installerPath);
            }

            if (success)
            {
                progressReporter?.ReportProgress(100);
                progressReporter?.ReportSuccess("Visual C++ Build Tools installation completed successfully!");
                return true;
            }
            else
            {
                progressReporter?.ReportError("Visual C++ Build Tools installation failed");
                return false;
            }
        }
        catch (Exception ex)
        {
            progressReporter?.ReportError($"Failed to install Visual C++ Build Tools: {ex.Message}");
            return false;
        }
    }
}