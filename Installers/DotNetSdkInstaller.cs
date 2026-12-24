using System.Runtime.InteropServices;

namespace DevToolInstaller.Installers;

public class DotNetSdkInstaller : IInstaller
{
    private readonly int _majorVersion;
    private string DownloadUrl = string.Empty;
    private string InstallerFileName = string.Empty;

    public string Name => $".NET {_majorVersion} SDK";
    public DevelopmentCategory Category => DevelopmentCategory.CSharp;
    public string Description => $".NET {_majorVersion}.0 development framework for building modern applications";
    public List<string> Dependencies => new();

    public DotNetSdkInstaller(int majorVersion)
    {
        _majorVersion = majorVersion;
        InitializeInstallerDetails();
    }

    private void InitializeInstallerDetails()
    {
        // aka.ms links always redirect to the newest SDK of that major version
        if (RuntimeInformation.OSArchitecture == Architecture.Arm64)
        {
            DownloadUrl = $"https://aka.ms/dotnet/{_majorVersion}.0/dotnet-sdk-win-arm64.exe";
            InstallerFileName = $"dotnet-sdk-{_majorVersion}.0-win-arm64.exe";
        }
        else // Default to x64
        {
            DownloadUrl = $"https://aka.ms/dotnet/{_majorVersion}.0/dotnet-sdk-win-x64.exe";
            InstallerFileName = $"dotnet-sdk-{_majorVersion}.0-win-x64.exe";
        }
    }

    public async Task<bool> IsInstalledAsync()
    {
        if (!await ProcessHelper.FindExecutableInPathAsync("dotnet.exe"))
        {
            return false;
        }

        var output = await ProcessHelper.GetCommandOutput("dotnet", "--list-sdks");
        return output != null && output.Split('\n').Any(line => line.TrimStart().StartsWith($"{_majorVersion}.0."));
    }

    public async Task<bool> InstallAsync(IProgressReporter? progressReporter = null, CancellationToken cancellationToken = default)
    {
        progressReporter?.ReportStatus($"Installing {Name}...");

        var tempPath = Path.GetTempPath();
        var installerPath = Path.Combine(tempPath, InstallerFileName);

        try
        {
            progressReporter?.ReportStatus($"Downloading {Name} installer...");
            progressReporter?.ReportProgress(10);
            await DownloadManager.DownloadFileAsync(DownloadUrl, installerPath, Name, progressReporter, cancellationToken);

            progressReporter?.ReportStatus($"Running {Name} installer...");
            progressReporter?.ReportProgress(50);
            var success = ProcessHelper.ExecuteInstaller(installerPath, "/quiet /norestart");

            progressReporter?.ReportStatus("Cleaning up...");
            progressReporter?.ReportProgress(90);
            if (File.Exists(installerPath))
            {
                File.Delete(installerPath);
            }

            if (success)
            {
                progressReporter?.ReportStatus("Refreshing environment variables...");
                progressReporter?.ReportProgress(95);
                ProcessHelper.RefreshEnvironmentVariables();
                progressReporter?.ReportProgress(100);
                progressReporter?.ReportSuccess($"{Name} installation completed successfully!");
                return true;
            }
            else
            {
                progressReporter?.ReportError($"{Name} installation failed");
                return false;
            }
        }
        catch (Exception ex)
        {
            progressReporter?.ReportError($"Failed to install {Name}: {ex.Message}");
            return false;
        }
    }
}