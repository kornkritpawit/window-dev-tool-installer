# คู่มือให้ AI agent ติดตั้งเครื่องมือ

ไฟล์นี้เขียนให้ AI agent (เช่น Claude Code) อ่านแล้วช่วยติดตั้งเครื่องมือชุดเดียวกับ DevToolInstaller

**วิธีใช้ (สำหรับคน):** เปิด terminal แบบ Administrator ในโฟลเดอร์โปรเจกต์นี้ เปิด agent แล้วพิมพ์ว่า

> อ่าน AGENT-INSTALL.md แล้วช่วยติดตั้งให้หน่อย

ถ้ายังไม่มี agent: `winget install --id Anthropic.ClaudeCode -e --source winget`

ถ้าต้องการลงครบทุกอย่างบนเครื่องใหม่ ใช้ `DevToolInstaller.exe` จะเร็วกว่า ไฟล์นี้เหมาะกับการเลือกลงบางตัว เครื่องที่มีของเดิมอยู่แล้ว หรือตอนที่ติดตั้งแล้วมีปัญหา

---

## กติกาสำหรับ agent

1. **ถามก่อนว่าจะลงอะไร** ให้ผู้ใช้เลือกเป็นกลุ่มหรือรายตัวจากตารางด้านล่าง อย่าลงทั้งหมดเอง
2. **ตรวจของเดิมก่อน** ถ้ามีแล้วให้ข้าม ห้ามถอน ลดเวอร์ชัน หรือสลับเวอร์ชันที่ใช้อยู่โดยไม่ถาม
3. **สรุปแผนแล้วรอผู้ใช้ตกลง** จึงเริ่มติดตั้ง
4. **ทีละตัว ตามลำดับในตาราง** ถ้าตัวไหนพลาด ให้อ่าน error และหาสาเหตุก่อน ถ้าแก้ไม่ได้ให้จดไว้แล้วทำตัวถัดไป เว้นแต่ตัวถัดไปต้องพึ่งตัวที่พลาด
5. **หัวข้อ "การตั้งค่า" ต้องขออนุญาตแยกทีละข้อ** และสำรองไฟล์เดิมก่อนแก้ทุกครั้ง
6. **ห้ามรีสตาร์ทเครื่อง** หรือปิดโปรแกรมที่ผู้ใช้เปิดอยู่โดยไม่ถาม
7. **ใช้เฉพาะแหล่งที่ระบุในไฟล์นี้** ถ้าหาแพ็กเกจไม่เจอ ให้แจ้งผู้ใช้ อย่าเลือกแพ็กเกจชื่อคล้ายกันมาแทน
8. **ตรวจผลจริงก่อนบอกว่าเสร็จ** ด้วยคำสั่งในคอลัมน์ "ตรวจ"

## ก่อนเริ่ม

```powershell
# ต้องได้ True ถ้าได้ False ให้ผู้ใช้เปิด terminal ใหม่แบบ Administrator
([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole('Administrators')

winget --version
winget source update
```

ถ้าไม่มี `winget` ให้ติดตั้งใน Windows PowerShell แบบ Administrator:

```powershell
$ProgressPreference = 'SilentlyContinue'
Install-PackageProvider -Name NuGet -Force | Out-Null
Install-Module -Name Microsoft.WinGet.Client -Force -Repository PSGallery | Out-Null
Repair-WinGetPackageManager -AllUsers
```

คำสั่งติดตั้งมาตรฐาน (แทน `<ID>` ด้วยค่าในตาราง):

```powershell
winget list --id <ID> -e          # ตรวจว่ามีหรือยัง
winget install --id <ID> -e --source winget --silent --accept-source-agreements --accept-package-agreements
```

หลังติดตั้งแต่ละตัว โหลด PATH ใหม่ก่อนตรวจผล:

```powershell
$env:Path = [Environment]::GetEnvironmentVariable('Path','Machine') + ';' + [Environment]::GetEnvironmentVariable('Path','User')
```

## รายการเครื่องมือ

### พื้นฐาน

| เครื่องมือ | winget ID | ตรวจ |
|---|---|---|
| Git | `Git.Git` | `git --version` |
| PowerShell 7 | `Microsoft.PowerShell` | `pwsh --version` |
| Windows Terminal | `Microsoft.WindowsTerminal` | `Get-AppxPackage Microsoft.WindowsTerminal` |
| VS Code | `Microsoft.VisualStudioCode` | `code --version` |
| Docker Desktop | `Docker.DockerDesktop` | `docker --version` |
| Oh My Posh | `JanDeDobbeleer.OhMyPosh` | `oh-my-posh version` |

### .NET

| เครื่องมือ | winget ID | ตรวจ |
|---|---|---|
| .NET 11 SDK (ตัวหลัก) | `Microsoft.DotNet.SDK.11` | `dotnet --list-sdks` มี `11.0.` |
| .NET 10 SDK (เฉพาะโปรเจกต์ที่ยังใช้ 10) | `Microsoft.DotNet.SDK.10` | `dotnet --list-sdks` มี `10.0.` |

> ลงคู่กันได้ `dotnet` จะใช้รุ่นใหม่สุดเอง เว้นแต่โปรเจกต์ล็อกรุ่นไว้ใน `global.json`

### Python (ทำตามลำดับ)

| เครื่องมือ | วิธีติดตั้ง | ตรวจ |
|---|---|---|
| Python 3.14 | ดูคำสั่งด้านล่าง | `python --version` |
| pip | `python -m pip install --upgrade pip` | `python -m pip --version` |
| Poetry | `python -m pip install poetry` | `poetry --version` |
| uv | winget `astral-sh.uv` | `uv --version` |
| Visual C++ Build Tools | ดูคำสั่งด้านล่าง (หลาย GB ใช้เวลานาน) | ใช้ `vswhere` ด้านล่าง |

```powershell
winget install --id Python.Python.3.14 -e --source winget --accept-source-agreements --accept-package-agreements --override "/quiet InstallAllUsers=1 PrependPath=1 Include_test=0"

winget install --id Microsoft.VisualStudio.BuildTools -e --source winget --accept-source-agreements --accept-package-agreements --override "--quiet --wait --norestart --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended"

# มี path ออกมา = ติดตั้งแล้ว
& "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath
```

> ถ้า `python --version` ขึ้นว่า "Python was not found" แปลว่าเจอ alias ของ Microsoft Store ไม่ใช่ Python จริง ให้ถือว่ายังไม่ได้ติดตั้ง

### Node.js (ทำตามลำดับ)

| เครื่องมือ | วิธีติดตั้ง | ตรวจ |
|---|---|---|
| NVM for Windows | winget `CoreyButler.NVMforWindows` | `nvm version` |
| Node.js 26 (LTS) | `nvm install 26` แล้ว `nvm use 26` | `node --version` |
| npm ล่าสุด | `npm install -g npm@latest` | `npm --version` |
| เครื่องมือ global | `npm install -g pnpm nodemon express-generator typescript tsx` | `npm list -g --depth=0` |

> ถ้าผู้ใช้มี Node.js เวอร์ชันอื่นอยู่ ให้ถามก่อนรัน `nvm use` เพราะจะเปลี่ยนเวอร์ชันของทั้งเครื่อง และแพ็กเกจ global ไม่ตามไปด้วย

### แอปทั่วไป

| เครื่องมือ | winget ID |
|---|---|
| Notepad++ | `Notepad++.Notepad++` |
| Postman | `Postman.Postman` |
| WireGuard | `WireGuard.WireGuard` |
| Google Chrome | `Google.Chrome` |
| Brave | `Brave.Brave` |
| Firefox | `Mozilla.Firefox` |
| Opera | `Opera.Opera` |

**RustDesk** ไม่มีใน winget แล้ว ให้โหลดจาก GitHub ของผู้พัฒนาโดยตรง:

```powershell
$asset = (Invoke-RestMethod https://api.github.com/repos/rustdesk/rustdesk/releases/latest).assets | Where-Object name -match '^rustdesk-[\d.]+-x86_64\.msi$'
$msi = Join-Path $env:TEMP $asset.name
Invoke-WebRequest $asset.browser_download_url -OutFile $msi
if ((Get-FileHash $msi -Algorithm SHA256).Hash -ne ($asset.digest -replace '^sha256:')) { throw 'SHA256 ไม่ตรง ห้ามติดตั้ง' }
Start-Process msiexec -ArgumentList "/i `"$msi`" /qn /norestart" -Wait
Test-Path "$env:ProgramFiles\RustDesk\rustdesk.exe"
```

## SSH Server (เฉพาะเมื่อผู้ใช้ขอ)

ทำตาม [context/docs/ssh-server.md](context/docs/ssh-server.md) ซึ่งตั้งให้ล็อกอินด้วย SSH key เท่านั้น อย่าเสนอหรือติดตั้งเองถ้าผู้ใช้ไม่ได้ขอ

## การตั้งค่า (ขออนุญาตทีละข้อ)

ค่าที่ใช้จริงอยู่ในโค้ด ให้เปิดไฟล์อ่านแล้วทำตาม อย่าเดาค่าเอง

| การตั้งค่า | ไฟล์อ้างอิง | ต้องบอกผู้ใช้ก่อน |
|---|---|---|
| VS Code extensions และ settings | `Installers/VSCodeInstaller.cs` | ทับค่าเดิมที่ชื่อซ้ำกัน และถอน GitHub Copilot ออก |
| PowerShell profile, ธีม, Windows Terminal | `Installers/OhMyPoshInstaller.cs`, `config/paradox.omp.json` | แก้ profile และเปลี่ยน default shell กับฟอนต์ของ Terminal |
| ฟอนต์ CaskaydiaMono Nerd Font และ TH Sarabun | `Installers/FontInstaller.cs` | เขียนลง `C:\Windows\Fonts` และ HKLM |
| Docker Desktop | `Installers/DockerDesktopInstaller.cs` | เปิดพร้อม Windows และโหลด image pgvector |
| Windows Explorer | `Installers/WindowsExplorerSettingsInstaller.cs` | Explorer จะปิดแล้วเปิดใหม่ |
| Browser | `Installers/BrowserSettingsInstaller.cs` | **ปิดตัวจำรหัสผ่านและ autofill** ของ Chrome, Edge, Brave, Opera |
| WSL2 | `Installers/WslConfigInstaller.cs` | จำกัด RAM ของ WSL ที่ 4 GB |

สำรองไฟล์ก่อนแก้: `Copy-Item <ไฟล์> "<ไฟล์>.bak-$(Get-Date -Format yyyyMMdd-HHmmss)"`

ไฟล์ JSON ให้ merge เฉพาะ key ที่ระบุ ห้ามเขียนทับทั้งไฟล์

## เมื่อเสร็จ

สรุปเป็นตารางให้ผู้ใช้: เครื่องมือ, เวอร์ชันที่ตรวจได้จริง, สถานะ (ติดตั้งใหม่ / มีอยู่แล้ว / ไม่สำเร็จพร้อมสาเหตุ) แล้วบอกว่าต้องเปิด terminal ใหม่ หรือรีสตาร์ทเครื่องเพราะตัวไหน
