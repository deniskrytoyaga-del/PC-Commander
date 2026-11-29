# PC Commander

PC Commander — Windows desktop control center built with C# and WPF.

## Development
- .NET 10 SDK
- Windows 10/11
- Visual Studio 2026 or .NET CLI

## Build
```powershell
dotnet restore PCCommander.sln
dotnet build PCCommander.sln -c Release
```

## Current status
Initial project scaffold. Hardware monitoring, task scheduling, game session capture, and other modules will be implemented incrementally. The UI must never report simulated hardware values or pretend an unsupported operation succeeded.

## Safety
System-level changes must be explicit, reversible where possible, and confirmed by the user. No stealth privilege escalation or disabling Windows security.
