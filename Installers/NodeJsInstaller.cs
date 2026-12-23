using System.Text.RegularExpressions;

namespace DevToolInstaller.Installers;

public class NodeJsInstaller : IInstaller
{
    // Active LTS major. nvm resolves it to the newest 26.x release.
    private const string NodeVersion = "26";

    public string Name => "Node.js LTS";
    public DevelopmentCategory Category => DevelopmentCategory.NodeJS;
    public string Description => $"Node.js {NodeVersion} (LTS) JavaScript runtime with npm included";
    public List<string> Dependencies => new() { "NVM for Windows" };

    public async Task<bool> IsInstalledAsync()
    {
        var nvmList = await ProcessHelper.GetCommandOutput("nvm", "list");
        if (string.IsNullOrWhiteSpace(nvmList) || !Regex.IsMatch(nvmList, $@"\b{NodeVersion}\.\d+\.\d+"))
        {
            return false;
        }

        return await ProcessHelper.FindExecutableInPathAsync("node.exe") &&
               await ProcessHelper.GetCommandOutput("node", "--version") is not null;
    }

    public async Task<bool> InstallAsync(IProgressReporter? progressReporter = null, CancellationToken cancellationToken = default)
    {
        progressReporter?.ReportStatus("Installing Node.js LTS via nvm...");

        try
        {
            progressReporter?.ReportStatus($"Installing Node.js {NodeVersion}...");
            progressReporter?.ReportProgress(40);
            var installSuccess = await ProcessHelper.ExecuteCommand("nvm", $"install {NodeVersion}");

            if (!installSuccess)
            {
                progressReporter?.ReportError("Node.js LTS installation failed");
                return false;
            }

            progressReporter?.ReportStatus($"Activating Node.js {NodeVersion}...");
            progressReporter?.ReportProgress(75);
            var useSuccess = await ProcessHelper.ExecuteCommand("nvm", $"use {NodeVersion}");

            if (!useSuccess)
            {
                progressReporter?.ReportError("Failed to activate Node.js LTS");
                return false;
            }

            progressReporter?.ReportStatus("Refreshing environment variables...");
            progressReporter?.ReportProgress(95);
            ProcessHelper.RefreshEnvironmentVariables();

            progressReporter?.ReportProgress(100);
            progressReporter?.ReportSuccess("Node.js LTS installation completed successfully!");
            return true;
        }
        catch (Exception ex)
        {
            progressReporter?.ReportError($"Failed to install Node.js LTS: {ex.Message}");
            return false;
        }
    }
}