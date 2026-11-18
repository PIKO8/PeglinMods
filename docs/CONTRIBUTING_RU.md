# Сборка решения

Установите .NET SDK с поддержкой C# 12, например .NET 8. Для сборки нужна установленная Peglin с игровыми DLL в `Peglin_Data/Managed/`. Локальный снимок исходников игры соответствует Peglin 2.0.12.

В PowerShell из корня репозитория:

```powershell
$env:PEGLIN_PATH = 'C:\Program Files (x86)\Steam\steamapps\common\Peglin'
dotnet build ContentLib.sln
```

Укажите в `PEGLIN_PATH` каталог игры, в котором находится `Peglin_Data`. В Bash используйте `export PEGLIN_PATH=/путь/к/Peglin`. Решение восстановит зависимости BepInEx и соберёт ProfileMod, ContentLib, DevMod, TestLibMod и MoreStatusEffects. Для запуска модов используйте BepInEx 5. Рядом с DLL ProfileMod нужна папка `Assets/` с двумя наборами ресурсов.
