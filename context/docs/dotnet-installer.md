# .NET SDK Installer

เอกสารนี้อธิบายการทำงานของตัวติดตั้ง .NET SDK ในหมวด C# ของแอปพลิเคชัน DevToolInstaller

## Overview

ชุดเครื่องมือ .NET ใช้ class เดียวคือ `DotNetSdkInstaller` ลงทะเบียนไว้ 2 รุ่น:

1. **`DotNetSdkInstaller(11)`** - ติดตั้ง .NET 11 SDK (ตัวหลัก)
2. **`DotNetSdkInstaller(10)`** - ติดตั้ง .NET 10 SDK สำหรับโปรเจกต์ที่ยังใช้ 10

ทั้งสองรุ่นลงคู่กันได้ `dotnet` จะใช้รุ่นใหม่สุดเอง เว้นแต่โปรเจกต์ล็อกรุ่นไว้ใน `global.json` ถ้าจะเพิ่มรุ่นถัดไป ให้เพิ่มบรรทัดใน `ToolRegistry.cs`

## DotNetSdkInstaller

### Purpose
ติดตั้ง **.NET SDK** ตามรุ่นหลักที่ส่งให้ constructor ในตารางด้านล่าง `<N>` คือ `11` หรือ `10`

### Details
- **Package Source**: ดาวน์โหลดโดยตรงจาก Microsoft (ลิงก์ aka.ms ที่ชี้ไปตัวล่าสุดเสมอ)
- **Target Version**: `<N>.0.x` ล่าสุด
- **Installation Method**: ดาวน์โหลด installer แล้วรันแบบ quiet
- **Category**: CSharp
- **Dependencies**: None

### Architecture Detection
Installer ตรวจสอบ CPU architecture อัตโนมัติและเลือก installer ที่เหมาะสม:

| Architecture | Download URL | Installer File |
|---|---|---|
| **ARM64** | `https://aka.ms/dotnet/<N>.0/dotnet-sdk-win-arm64.exe` | `dotnet-sdk-<N>.0-win-arm64.exe` |
| **x64** (default) | `https://aka.ms/dotnet/<N>.0/dotnet-sdk-win-x64.exe` | `dotnet-sdk-<N>.0-win-x64.exe` |

การตรวจสอบ architecture ใช้ `RuntimeInformation.OSArchitecture` จาก `System.Runtime.InteropServices`

### Installation Process
1. ดาวน์โหลดไฟล์ installer ตาม architecture ไปยัง temp directory
2. รัน installer ด้วย arguments: `/quiet /norestart`
   - `/quiet` — ไม่แสดง UI
   - `/norestart` — ไม่รีสตาร์ทเครื่องอัตโนมัติ
3. ลบไฟล์ installer หลังติดตั้งเสร็จ
4. Refresh environment variables เพื่อให้ `dotnet` command พร้อมใช้งานทันที

### IsInstalled Logic
การตรวจสอบมี 2 ขั้นตอน:
1. ตรวจสอบว่า `dotnet.exe` อยู่ใน PATH ผ่าน `FindExecutableInPathAsync`
2. รัน `dotnet --list-sdks` แล้วตรวจสอบว่ามีบรรทัดที่ขึ้นต้นด้วย `<N>.0.` หรือไม่

> ทั้งสองเงื่อนไขต้องผ่านจึงจะถือว่าติดตั้งแล้ว — ต้องมีทั้ง dotnet command และ SDK รุ่นหลักเดียวกัน การมี 10 อยู่แล้วไม่ได้ทำให้ 11 ถูกข้าม

## Usage in Application

Installer นี้ถูกลงทะเบียนใน ToolRegistry และเข้าถึงได้ผ่าน:
- เมนูหมวด "C# Development"
- การเลือกติดตั้งรายเครื่องมือ
- ไม่มี dependency กับ installer อื่น — ติดตั้งได้อิสระ

## Error Handling and Verification

- ตรวจสอบ architecture ก่อนดาวน์โหลดเพื่อเลือก installer ที่ถูกต้อง
- จัดการไฟล์ installer ชั่วคราว (ดาวน์โหลดแล้วลบ)
- Refresh environment variables หลังติดตั้งสำเร็จ
- รองรับการรายงานสถานะแบบละเอียดเพื่อการดีบัก