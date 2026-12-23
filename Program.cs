using DevToolInstaller;
using System.Runtime.InteropServices;

// Check OS compatibility
var minWindowsVersion = new Version(10, 0, 10240);

if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ||
    RuntimeInformation.OSArchitecture != Architecture.X64 ||
    Environment.OSVersion.Version < minWindowsVersion)
{
    ConsoleHelper.WriteError("This application requires Windows 10 (version 10.0.10240) or Windows 11, running on x64 architecture.");
    ConsoleHelper.WriteError($"Current OS: {Environment.OSVersion.VersionString}");
    ConsoleHelper.WriteError($"Current Architecture: {RuntimeInformation.OSArchitecture}");
    Console.WriteLine("Press any key to exit...");
    try
    {
        Console.ReadKey();
    }
    catch (InvalidOperationException)
    {
        // Handle cases where console input is not available
        System.Threading.Thread.Sleep(2000);
    }
    Environment.Exit(1);
}

// Auto-elevate to administrator (required for font installation, winget, etc.)
if (!ProcessHelper.IsAdministrator())
{
    ConsoleHelper.WriteWarning("Administrator privileges required. Restarting as administrator...");
    ProcessHelper.RestartAsAdministrator();
    return;
}

// Check and install winget if needed
await EnsureWingetInstalledAsync();

// Update winget source to ensure latest package versions
await UpdateWingetSourceAsync();

Console.Title = "DevToolInstaller";

using var menuSystem = new MenuSystem();
await menuSystem.RunAsync();

static async Task EnsureWingetInstalledAsync()
{
    if (await ProcessHelper.FindExecutableInPathAsync("winget"))
    {
        return; // winget is already installed
    }

    ConsoleHelper.WriteInfo("winget not found. Installing winget (this can take a few minutes)...");

    // Microsoft's documented way to install winget together with the components it depends on
    const string script =
        "$ErrorActionPreference='Stop'; $ProgressPreference='SilentlyContinue'; " +
        "Install-PackageProvider -Name NuGet -Force | Out-Null; " +
        "Install-Module -Name Microsoft.WinGet.Client -Force -Repository PSGallery | Out-Null; " +
        "Repair-WinGetPackageManager -AllUsers";
    await ProcessHelper.GetCommandOutput("powershell", $"-NoProfile -ExecutionPolicy Bypass -Command \"{script}\"");
    ProcessHelper.RefreshEnvironmentVariables();

    if (await ProcessHelper.FindExecutableInPathAsync("winget"))
    {
        ConsoleHelper.WriteSuccess("winget installed successfully!");
    }
    else
    {
        ConsoleHelper.WriteWarning("Failed to install winget. Some installers may not work properly.");
    }
}

static async Task UpdateWingetSourceAsync()
{
    if (!await ProcessHelper.FindExecutableInPathAsync("winget"))
    {
        return;
    }

    ConsoleHelper.WriteInfo("Updating winget source for latest package versions...");
    try
    {
        await ProcessHelper.GetCommandOutput("winget", "source update");
        ConsoleHelper.WriteSuccess("winget source updated.");
    }
    catch
    {
        // Non-critical — continue even if source update fails
    }
}