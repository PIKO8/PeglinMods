# Сборка решения

Установите .NET SDK с поддержкой C# 12, например .NET 8. Для сборки нужна установленная Peglin с игровыми DLL в `Peglin_Data/Managed/`. Локальный снимок исходников игры соответствует Peglin 2.0.12.

В PowerShell из корня репозитория:

```powershell
$env:PEGLIN_PATH = 'C:\Program Files (x86)\Steam\steamapps\common\Peglin'
dotnet build ContentLib.sln
```

Укажите в `PEGLIN_PATH` каталог игры, в котором находится `Peglin_Data`. В Bash используйте `export PEGLIN_PATH=/путь/к/Peglin`. Решение восстановит зависимости BepInEx и соберёт ProfileMod, ContentLib, DevMod, TestLibMod и MoreStatusEffects. Для запуска модов используйте BepInEx 5. Для ProfileMod достаточно `ProfileMod.dll`. Иконки встроены в сборку.

## ZIP для Thunderstore

Сборщику нужны Python 3.9+, .NET SDK 8+ и установленная Peglin.

Из общей папки, в которой находятся `PeglinModsProject` и `Assets`, выполните следующую команду. Если `PEGLIN_PATH` ещё не задан, передайте путь к игре через `--peglin-path`.

```powershell
python .\PeglinModsProject\build_thunderstore.py
```

Команда собирает DLL в Release и создаёт отдельный `dist/<Мод>.zip` для каждого мода. Файлы и папки из `Assets/<Мод>/` попадают в `Assets/` внутри ZIP с сохранением вложенности.

```powershell
# Собрать только один мод
python .\PeglinModsProject\build_thunderstore.py MoreStatusEffects

# Собрать все архивы для загрузки на Thunderstore и установки через мод-менеджер
python .\PeglinModsProject\build_thunderstore.py --manager
```

Режим `--manager` пишет архивы в `dist/thunderstore/` и кладёт DLL и ресурсы в `plugins/` и `plugins/Assets/` внутри ZIP. Это сохраняет структуру ресурсов при установке через мод-менеджер. Метаданные лежат в корне обоих вариантов ZIP. [Правила упаковки Thunderstore](https://wiki.thunderstore.io/mods/packaging-your-mods)

Версия пакета берётся из свойства `Version` проекта. Настройки пакетов лежат в `thunderstore/packages.json`. Перед публикацией проверьте `team` и имена пакетов. Межмодовые зависимости используют этот namespace и версии соответствующих проектов, поэтому нужные пакеты должны быть доступны на Thunderstore к моменту установки. Стартовые иконки можно заменить в `thunderstore/icons/<Мод>.png`. Каждая должна быть PNG размером 256×256.

Текст для страницы мода хранится в `README.thunderstore.md` рядом с его `.csproj`. Сборщик помещает этот файл в корень ZIP под именем `README.md`. Для каждого выбранного мода требуется отдельный файл.
