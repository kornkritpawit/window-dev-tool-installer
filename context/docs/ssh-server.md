# SSH Server (OpenSSH) บน Windows

คู่มือตั้งเครื่อง Windows ให้ SSH เข้ามาได้ โดยใช้ OpenSSH Server ที่มากับ Windows

> หัวข้อนี้ทำเองหรือให้ AI agent ทำ ไม่ได้อยู่ใน `DevToolInstaller.exe` เพราะเป็นการเปิดให้เข้าเครื่องจากภายนอก และต้องใช้ public key ของแต่ละคน

## ผลลัพธ์ที่ได้

| หัวข้อ | ค่า |
|---|---|
| โปรแกรม | OpenSSH Server (Windows capability) |
| พอร์ต | 22 |
| วิธีล็อกอิน | SSH key เท่านั้น ปิดการใช้รหัสผ่าน |
| เปิดพร้อม Windows | ใช่ |
| Firewall | เปิดพอร์ต 22 เฉพาะเครือข่ายแบบ Private |
| Shell เริ่มต้น | `cmd.exe` (ค่าเดิมของ Windows) |

ใช้ได้กับ Windows 11 และ Windows 10 1809 (build 17763) ขึ้นไป

## 1. สร้าง key (ทำที่เครื่องที่จะใช้เชื่อมต่อ)

ถ้ามี key อยู่แล้วให้ข้ามไป

```powershell
ssh-keygen -t ed25519
Get-Content "$env:USERPROFILE\.ssh\id_ed25519.pub"
```

คัดลอกบรรทัดที่ขึ้นต้นด้วย `ssh-ed25519` ไปใช้ในขั้นที่ 3

**ใช้เฉพาะไฟล์ `.pub`** ไฟล์ `id_ed25519` (ไม่มี `.pub`) คือกุญแจลับ ห้ามส่งให้ใครหรือคัดลอกไปเครื่องอื่น

## 2. ติดตั้ง (ทำที่เครื่อง server)

ขั้นที่ 2 ถึง 5 ให้ทำใน **Windows PowerShell แบบ Administrator** และทำต่อเนื่องให้จบ เพราะค่าเริ่มต้นยังยอมให้ล็อกอินด้วยรหัสผ่านจนกว่าจะทำขั้นที่ 4

```powershell
Add-WindowsCapability -Online -Name OpenSSH.Server~~~~0.0.1.0

# การ start ครั้งแรกจะสร้าง C:\ProgramData\ssh และ sshd_config
Start-Service sshd
Set-Service sshd -StartupType Automatic
```

## 3. ใส่ public key

Windows เก็บ key ของผู้ใช้ที่เป็น Administrator แยกจากผู้ใช้ทั่วไป ให้ทำแบบใดแบบหนึ่ง

**ผู้ใช้ที่อยู่ในกลุ่ม Administrators** (key ในไฟล์นี้ล็อกอินได้ทุกบัญชีที่เป็น admin)

```powershell
$key  = 'วาง public key ทั้งบรรทัดตรงนี้'
$file = "$env:ProgramData\ssh\administrators_authorized_keys"
Add-Content -Path $file -Value $key -Encoding ascii

# ให้สิทธิ์เฉพาะ Administrators และ SYSTEM ไม่เช่นนั้น sshd จะไม่ยอมใช้ไฟล์นี้
icacls.exe $file /inheritance:r /grant '*S-1-5-32-544:F' /grant '*S-1-5-18:F'
```

**ผู้ใช้ทั่วไป** (ต้องล็อกอิน Windows ด้วยบัญชีนั้นก่อนรัน)

```powershell
$key = 'วาง public key ทั้งบรรทัดตรงนี้'
New-Item -ItemType Directory -Force "$env:USERPROFILE\.ssh" | Out-Null
Add-Content -Path "$env:USERPROFILE\.ssh\authorized_keys" -Value $key -Encoding ascii
```

## 4. ปิดการล็อกอินด้วยรหัสผ่าน

ค่าต้องอยู่ **บนสุดของไฟล์** ถ้าต่อท้ายไฟล์ จะไปอยู่ใต้ `Match Group administrators` และมีผลกับ admin เท่านั้น

```powershell
$cfg = "$env:ProgramData\ssh\sshd_config"
if (-not (Select-String -Path $cfg -Pattern '^# Key-only login' -Quiet)) {
    Copy-Item $cfg "$cfg.bak-$(Get-Date -Format yyyyMMdd-HHmmss)"
    $block = '# Key-only login',
             'PubkeyAuthentication yes',
             'AuthenticationMethods publickey',
             'PasswordAuthentication no',
             'KbdInteractiveAuthentication no',
             ''
    Set-Content $cfg -Value ($block + (Get-Content $cfg)) -Encoding ascii
}

# restart เฉพาะเมื่อ config ถูกต้อง
& "$env:WINDIR\System32\OpenSSH\sshd.exe" -t
if ($LASTEXITCODE -eq 0) { Restart-Service sshd } else { Write-Warning 'sshd_config ไม่ถูกต้อง ยังไม่ได้ restart' }
```

## 5. Firewall

```powershell
if (-not (Get-NetFirewallRule -Name OpenSSH-Server-In-TCP -ErrorAction SilentlyContinue)) {
    New-NetFirewallRule -Name OpenSSH-Server-In-TCP -DisplayName 'OpenSSH SSH Server (sshd)' -Direction Inbound -Protocol TCP -LocalPort 22 -Action Allow | Out-Null
}
Set-NetFirewallRule -Name OpenSSH-Server-In-TCP -Enabled True -Profile Private

# ตรวจว่า firewall เปิดอยู่ และเครือข่ายเป็นแบบไหน
Get-NetFirewallProfile | Select-Object Name, Enabled
Get-NetConnectionProfile | Select-Object InterfaceAlias, NetworkCategory
```

กฎนี้มีผลก็ต่อเมื่อ firewall เปิดอยู่ (`Enabled` เป็น `True`) อย่าปิด firewall เพื่อให้ SSH เข้าได้

ถ้าเครือข่ายที่ใช้เชื่อมต่อเป็น `Public` จะเข้าไม่ได้ ให้เลือกวิธีใดวิธีหนึ่ง:

```powershell
# เครือข่ายบ้านหรือออฟฟิศที่ไว้ใจได้: เปลี่ยนเป็น Private
Set-NetConnectionProfile -InterfaceAlias 'ชื่อ interface' -NetworkCategory Private

# เข้าผ่าน VPN เช่น WireGuard: เปิดเฉพาะช่วง IP ของ VPN
Set-NetFirewallRule -Name OpenSSH-Server-In-TCP -Profile Any -RemoteAddress 'ช่วง IP ของ VPN'
```

ถ้าต้องเข้าจากนอกเครือข่าย ให้ผ่าน VPN อย่า forward พอร์ต 22 ออกอินเทอร์เน็ตโดยตรง

## 6. ทดสอบ

ดูชื่อผู้ใช้และ IP ที่เครื่อง server:

```powershell
$env:USERNAME
Get-NetIPAddress -AddressFamily IPv4 | Select-Object InterfaceAlias, IPAddress
```

ทดสอบจากอีกเครื่อง:

```powershell
# ต้องเข้าได้โดยไม่ถามรหัสผ่านของ Windows (อาจถาม passphrase ของ key ถ้าตั้งไว้)
ssh ชื่อผู้ใช้@IP

# ต้องถูกปฏิเสธด้วยข้อความ Permission denied (publickey)
ssh -o PubkeyAuthentication=no ชื่อผู้ใช้@IP
```

## แก้ปัญหา

| อาการ | สาเหตุที่พบบ่อย |
|---|---|
| `Permission denied (publickey)` ทั้งที่ใส่ key แล้ว | ผู้ใช้เป็น admin แต่ใส่ key ไว้ใน `.ssh\authorized_keys` หรือสิทธิ์ไฟล์ไม่ถูก (ขั้นที่ 3) |
| `Connection timed out` | Firewall บล็อก หรือเครือข่ายเป็น `Public` (ขั้นที่ 5) |
| `Connection refused` | service ไม่ทำงาน ตรวจด้วย `Get-Service sshd` |
| `Add-WindowsCapability` ล้มเหลว | เครื่ององค์กรที่ใช้ WSUS อาจบล็อกการโหลด ให้ติดต่อผู้ดูแลระบบ |

ดู log: `Get-WinEvent -LogName OpenSSH/Operational -MaxEvents 20`

## ถอนการติดตั้ง

```powershell
Stop-Service sshd
Remove-WindowsCapability -Online -Name OpenSSH.Server~~~~0.0.1.0
```

## สำหรับ AI agent

- ทำเฉพาะเมื่อผู้ใช้ขอ SSH server โดยตรง และขออนุญาตก่อนเปิดพอร์ต
- ขอเฉพาะ **public key** จากผู้ใช้ ห้ามขอ อ่าน หรือแสดงกุญแจลับ
- ถ้าเครื่องมี `sshd_config` หรือ key เดิมอยู่ ให้แสดงส่วนที่จะเปลี่ยนก่อน และห้ามลบ key เดิม
- ถ้ากำลังเชื่อมต่อผ่าน SSH อยู่ ห้ามปิด session เดิมจนกว่าจะเปิด session ใหม่ด้วย key สำเร็จ
- ห้ามบันทึก key ชื่อผู้ใช้ หรือ IP ลงใน repo

## อ้างอิง

- [Get started with OpenSSH for Windows](https://learn.microsoft.com/en-us/windows-server/administration/openssh/openssh_install_firstuse)
- [Key-based authentication in OpenSSH for Windows](https://learn.microsoft.com/en-us/windows-server/administration/openssh/openssh_keymanagement)
