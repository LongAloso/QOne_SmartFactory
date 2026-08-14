# Troubleshooting

## Visual Studio shows `0 of 80 projects` and every project is unloaded

On the current workstation, .NET SDK 8.0.424 contains an incomplete legacy workload manifest:

```text
Microsoft.NET.Workload.Emscripten.net6 was not found but is required by
microsoft.net.workload.mono.toolchain.net6
```

The QOne_SmartFactory projects do not use Mono, WebAssembly or Emscripten. To open the solution immediately:

1. Close all Visual Studio windows.
2. Double-click `Open-QOne_SmartFactory.cmd` at the repository root.
3. The launcher disables the optional workload resolver only for that Visual Studio process.

Permanent machine repair:

1. Open **Visual Studio Installer** as Administrator.
2. Select Visual Studio Community 2026 → **More** → **Repair**.
3. Confirm **ASP.NET and web development** and **.NET 8 SDK/targeting pack** are installed.
4. Restart Windows after repair.
5. Open `QOne_SmartFactory.sln` normally and verify projects load.

If repair does not remove the stale manifest, an administrator should repair/reinstall .NET SDK 8.0.424. Do not manually delete SDK manifest directories unless a recoverable backup has been created.
