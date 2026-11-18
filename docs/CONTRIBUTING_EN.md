# Build the solution

Install a .NET SDK with C# 12 support, such as .NET 8. Use a Peglin installation that has the managed assemblies in `Peglin_Data/Managed/`. The repository's game reference snapshot is Peglin 2.0.12.

In PowerShell, from the repository root:

```powershell
$env:PEGLIN_PATH = 'C:\Program Files (x86)\Steam\steamapps\common\Peglin'
dotnet build ContentLib.sln
```

Set `PEGLIN_PATH` to the game directory containing `Peglin_Data`. In Bash-compatible shells, use `export PEGLIN_PATH=/path/to/Peglin`. The build restores the BepInEx packages and compiles ProfileMod, ContentLib, DevMod, TestLibMod and MoreStatusEffects. Install them in a BepInEx 5 setup to exercise their Unity hooks. For ProfileMod, include the required asset bundles alongside the DLL in its `Assets/` directory.
