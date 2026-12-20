# Install the Winnovative PDF Next Self-hosted Service on Windows

This topic shows how to run, install, update and uninstall the Winnovative PDF Next Self-hosted Service on Windows 10, Windows 11 and Windows Server, x64 and ARM64. The commands are run in PowerShell, in the folder of the service.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/install-the-service-on-windows.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.ps1` | Try the Service Without Installing It | 1 |
| `Sample2.ps1` | Install the Service to Start with the System | 1 |
| `Sample3.ps1` | Install the Service for Your Account | 1 |
| `Sample4.ps1` | Start, Stop and Check the Service | 4 |
| `Sample5.ps1` | Install a Newer Version | 2 |
| `Sample6.ps1` | Uninstall the Service | 2 |
| `Sample7.ps1` | Several Services on One Machine | 4 |
| `Sample8.ps1` | When Windows Refuses the Script | 1 |

## Sample1.ps1: Try the Service Without Installing It

```powershell
.\manage.ps1 run
```

## Sample2.ps1: Install the Service to Start with the System

```powershell
.\manage.ps1 install -Mode server
```

## Sample3.ps1: Install the Service for Your Account

```powershell
.\manage.ps1 install -Mode user
```

## Sample4.ps1: Start, Stop and Check the Service

```powershell
.\manage.ps1 status
.\manage.ps1 stop
.\manage.ps1 start
.\manage.ps1 list
```

## Sample5.ps1: Install a Newer Version

```powershell
.\manage.ps1 stop -All
.\manage.ps1 start -All
```

## Sample6.ps1: Uninstall the Service

```powershell
.\manage.ps1 uninstall
.\manage.ps1 uninstall -Purge
```

## Sample7.ps1: Several Services on One Machine

```powershell
.\manage.ps1 install -Mode server -Instance reports -Port 8461
.\manage.ps1 status -Instance reports
.\manage.ps1 stop -Instance reports
.\manage.ps1 uninstall -Instance reports
```

## Sample8.ps1: When Windows Refuses the Script

```powershell
powershell -ExecutionPolicy Bypass -File .\manage.ps1 install -Mode server
```
