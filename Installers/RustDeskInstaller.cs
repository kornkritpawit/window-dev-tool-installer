namespace DevToolInstaller.Installers;

public class RustDeskInstaller : IInstaller
{
    private const string InstallerFileName = "RustDeskSetup.msi";

    public string Name => "RustDesk";
    public DevelopmentCategory Category => DevelopmentCategory.CrossPlatform;
    public string Description => "Open-source remote desktop client with self-hosted server support";
    public List<string> Dependencies => new();

    public async Task<bool> IsInstalledAsync()
    {
        if (await ProcessHelper.FindExecutableInPathAsync("rustdesk.exe"))
        {
            return true;
        }

        if (ProcessHelper.IsToolInstalled("RustDesk"))
        {
            return true;
        }

        // Check common install locations
        var possiblePaths = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "RustDesk", "rustdesk.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "RustDesk", "rustdesk.exe"),
        };

        foreach (var path in possiblePaths)
        {
            if (File.Exists(path))
            {
                return true;
            }
        }

        return false;
    }

    public async Task<bool> InstallAsync(IProgressReporter? progressReporter = null, CancellationToken cancellationToken = default)
    {
        progressReporter?.ReportStatus("Installing RustDesk...");

        try
        {
            // RustDesk was removed from winget in 2026, so install the MSI from its GitHub releases
            progressReporter?.ReportStatus("Finding the latest RustDesk release...");
            progressReporter?.ReportProgress(10);
            var downloadUrl = await GitHubReleases.FindAssetUrlAsync("rustdesk/rustdesk", @"^rustdesk-[\d.]+-x86_64\.msi$", cancellationToken);
            if (downloadUrl == null)
            {
                progressReporter?.ReportError("Could not find a RustDesk installer. Install it manually from https://github.com/rustdesk/rustdesk/releases");
                return false;
            }

            var installerPath = Path.Combine(Path.GetTempPath(), InstallerFileName);
            await DownloadManager.DownloadFileAsync(downloadUrl, installerPath, Name, progressReporter, cancellationToken);

            progressReporter?.ReportStatus("Running RustDesk installer...");
            progressReporter?.ReportProgress(70);
            var success = ProcessHelper.ExecuteMsiInstaller(installerPath);

            if (File.Exists(installerPath))
            {
                File.Delete(installerPath);
            }

            // A zero exit code alone does not prove the MSI installed (see ExecuteMsiInstaller)
            if (success && await IsInstalledAsync())
            {
                progressReporter?.ReportProgress(100);
                progressReporter?.ReportSuccess("RustDesk installation completed successfully!");
                return true;
            }

            progressReporter?.ReportError("RustDesk installation failed");
            return false;
        }
        catch (Exception ex)
        {
            progressReporter?.ReportError($"Failed to install RustDesk: {ex.Message}");
            return false;
        }
    }
}