# Build the solution

Install a .NET SDK with C# 12 support, such as .NET 8. Use a Peglin installation that has the managed assemblies in `Peglin_Data/Managed/`. The build uses the installed game's DLLs.

In PowerShell, from the repository root:

```powershell
$env:PEGLIN_PATH = 'C:\Program Files (x86)\Steam\steamapps\common\Peglin'
dotnet build ContentLib.sln
```

Set `PEGLIN_PATH` to the game directory containing `Peglin_Data`. In Bash-compatible shells, use `export PEGLIN_PATH=/path/to/Peglin`. The build restores the BepInEx packages and compiles all seven projects, including OrbGuide. Install them in a BepInEx 5 setup to exercise their Unity hooks. ProfileMod needs only `ProfileMod.dll`. The project embeds its PNG resources at build time.
