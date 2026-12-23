using System.Collections.Generic;
using ProfileMod.Api.MiniLang;

namespace ProfileMod.Internal;

public static class InternalLocInit
{
  public static void Init()
  {
    MiniLocalization.AddTranslations("en", new Dictionary<string, string>()
    {
      ["lang"] = "English",
      ["profilemod.panel.last_launch"] = "Last launch",
      ["profilemod.panel.loaded"] = "Mods loaded",
      ["profilemod.panel.choose_mod"] = "Choose a mod to see its details",
      ["profilemod.panel.back"] = "Back",
      ["profilemod.panel.installed"] = "Installed mods",
      ["profilemod.panel.version"] = "Game version",
      ["profilemod.panel.play"] = "Play",
      ["profilemod.panel.beta"] = "Default saves are locked in beta. Create a profile to play.",
      ["profilemod.panel.changed"] = "The mod list has changed. You can review the changes before launching.",
      ["profilemod.panel.same"] = "Mod list unchanged since last launch.",
      ["profilemod.panel.first"] = "No previous mod list for this profile.",
      ["profilemod.panel.invalid"] = "Could not read mods_list.json. Check the file in the profile folder.",
      ["profilemod.panel.cancel"] = "Cancel",
      ["profilemod.panel.language"] = "Select a language",
      #region panel
      ["profilemod.panel.choice_profile"] = "Choosing a profile",
      ["profilemod.panel.createprofile"] = "Create Profile",
      ["profilemod.panel.open_folder"] = "Open Folder",
      ["profilemod.panel.mods_list"] = "Mods",
      ["profilemod.panel.exit"] = "Exit",
      ["profilemod.panel.vanillaprofilename"] = "Default Save",
      #endregion
      
      #region createprofile
      ["profilemod.createprofile.simple.name"] = "Profile Name",
      ["profilemod.createprofile.simple.id"] = "Profile Id",
      ["profilemod.createprofile.simple.copy_base"] = "Copy base save",
      ["profilemod.createprofile.simple.can_unlock_achievements"] = "Can unlock achievements",
      ["profilemod.createprofile.simple.warn.id_exists"] = "Profile with id '{0}' already exists. Auto updated.\\nAgain press 'Create' to create profile.",
      ["profilemod.createprofile.simple.error.id_exists"] = "Profile with id {0} already exists.",
      ["profilemod.createprofile.simple.error.id_empty"] = "Profile id can't be empty",
      ["profilemod.createprofile.simple.error.name_empty"] = "Profile name can't be empty",
      
      ["profilemod.createprofile.button.create"] = "Create",
      #endregion
      
      #region modlist
      ["profilemod.modlist.entry.id"] = "Id",
      ["profilemod.modlist.entry.name"] = "Name",
      ["profilemod.modlist.entry.author"] = "Author",
      ["profilemod.modlist.entry.authors"] = "Authors",
      ["profilemod.modlist.entry.version"] = "Version",
      ["profilemod.modlist.entry.tag"] = "Tag",
      ["profilemod.modlist.entry.tags"] = "Tags",
      #endregion

      #region mod_info
      ["profilemod.modinfo.tag.content"] = "Content",
      ["profilemod.modinfo.tag.util"] = "Util",
      ["profilemod.modinfo.tag.lib"] = "Lib",
      ["profilemod.modinfo.tag.dev"] = "Dev",
      ["profilemod.modinfo.tag.qol"] = "QoL",
      
      ["profilemod.modinfo.progression.label"] = "Progression",
      ["profilemod.modinfo.progression.none"] = "None",
      ["profilemod.modinfo.progression.potential"] = "Potential",
      ["profilemod.modinfo.progression.onuse"] = "On use",
      ["profilemod.modinfo.progression.passive"] = "Passive",
      ["profilemod.modinfo.progression.unknown"] = "Unknown",
      
      ["profilemod.modinfo.difficulty.label"] = "Difficulty",
      ["profilemod.modinfo.difficulty.none"] = "None",
      ["profilemod.modinfo.difficulty.easier"] = "Easier",
      ["profilemod.modinfo.difficulty.harder"] = "Harder",
      ["profilemod.modinfo.difficulty.mixed"] = "Mixed",
      ["profilemod.modinfo.difficulty.unknown"] = "Unknown",
      #endregion
      
      ["profilemod.vanillaplaybutton.content.heading"] = "Are you sure?",
      ["profilemod.vanillaplaybutton.content.message"] = "Mods that add content are installed.\nLoading the default save may corrupt it when you play without mods later.\nAre you sure you want to continue?",
      
      ["profilemod.vanillaplaybutton.beta.heading"] = "Beta Restriction",
      ["profilemod.vanillaplaybutton.beta.message"] = "ProfileMod is currently in Beta.\nTo prevent errors, loading a vanilla save is disabled.\nPlease create a new profile.",
      
      ["profilemod.modschanged.heading"]  = "Mods have changed",
      ["profilemod.modschanged.added"]    = "added",
      ["profilemod.modschanged.removed"]  = "removed",
      ["profilemod.modschanged.more"]     = "and {0} more",
      ["profilemod.modschanged.confirm"]  = "Continue",
    });
    MiniLocalization.AddTranslations("ru", new Dictionary<string, string>()
    {
      ["lang"] = "Русский",
      ["profilemod.panel.last_launch"] = "Последний запуск",
      ["profilemod.panel.loaded"] = "Загружено модов",
      ["profilemod.panel.choose_mod"] = "Выберите мод, чтобы увидеть подробности",
      ["profilemod.panel.back"] = "Назад",
      ["profilemod.panel.installed"] = "Установлено модов",
      ["profilemod.panel.version"] = "Версия игры",
      ["profilemod.panel.play"] = "Играть",
      ["profilemod.panel.beta"] = "В бета-версии стандартное сохранение защищено от запуска. Создайте профиль для игры.",
      ["profilemod.panel.changed"] = "Список модов изменился. Перед запуском можно будет проверить изменения.",
      ["profilemod.panel.same"] = "Список модов не изменился с прошлого запуска.",
      ["profilemod.panel.first"] = "Для этого профиля ещё нет сохранённого списка модов.",
      ["profilemod.panel.invalid"] = "Не удалось прочитать mods_list.json. Проверьте файл в папке профиля.",
      ["profilemod.panel.cancel"] = "Отмена",
      ["profilemod.panel.language"] = "Выберите язык",
      #region panel
      ["profilemod.panel.choice_profile"] = "Выбор профиля",
      ["profilemod.panel.createprofile"] = "Создать профиль",
      ["profilemod.panel.open_folder"] = "Открыть папку",
      ["profilemod.panel.mods_list"] = "Моды",
      ["profilemod.panel.exit"] = "Выйти",
      ["profilemod.panel.vanillaprofilename"] = "Стандартное сохранение",
      #endregion
      
      #region createprofile
      ["profilemod.createprofile.simple.name"] = "Название",
      ["profilemod.createprofile.simple.id"] = "Идентификатор",
      ["profilemod.createprofile.simple.copy_base"] = "Копировать стандартное сохранение",
      ["profilemod.createprofile.simple.can_unlock_achievements"] = "Разрешить разблокировку достижений",
      ["profilemod.createprofile.simple.warn.id_exists"] = "Профиль с идентификатором '{0}' уже существует. Индекс обновлен.\nПовторно нажмите «Создать» для создания нового профиля",
      ["profilemod.createprofile.simple.error.id_exists"] = "Профиль с идентификатором '{0}' уже существует.",
      ["profilemod.createprofile.simple.error.id_empty"] = "Идентификатор не может быть пустым",
      ["profilemod.createprofile.simple.error.name_empty"] = "Название не может быть пустым",
      
      ["profilemod.createprofile.button.create"] = "Создать",
      #endregion
      
      #region modlist
      ["profilemod.modlist.entry.id"] = "Идентификатор",
      ["profilemod.modlist.entry.name"] = "Название",
      ["profilemod.modlist.entry.author"] = "Автор",
      ["profilemod.modlist.entry.authors"] = "Авторы",
      ["profilemod.modlist.entry.version"] = "Версия",
      ["profilemod.modlist.entry.tag"] = "Тег",
      ["profilemod.modlist.entry.tags"] = "Теги",
      #endregion
      
      #region mod_info
      ["profilemod.modinfo.tag.content"] = "Контент",
      ["profilemod.modinfo.tag.util"] = "Утилита",
      ["profilemod.modinfo.tag.lib"] = "Библиотека",
      ["profilemod.modinfo.tag.dev"] = "Для разработчиков",
      ["profilemod.modinfo.tag.qol"] = "Удобство",
      
      ["profilemod.modinfo.progression.label"] = "Влияние на прогрессию",
      ["profilemod.modinfo.progression.none"] = "Отсутствует",
      ["profilemod.modinfo.progression.potential"] = "Потенциальное",
      ["profilemod.modinfo.progression.onuse"] = "При использовании",
      ["profilemod.modinfo.progression.passive"] = "Пассивное",
      ["profilemod.modinfo.progression.unknown"] = "Неизвестно",
      
      ["profilemod.modinfo.difficulty.label"] = "Влияние на сложность",
      ["profilemod.modinfo.difficulty.none"] = "Отсутствует",
      ["profilemod.modinfo.difficulty.easier"] = "Облегчает",
      ["profilemod.modinfo.difficulty.harder"] = "Усложняет",
      ["profilemod.modinfo.difficulty.mixed"] = "Смешанное",
      ["profilemod.modinfo.difficulty.unknown"] = "Неизвестно",
      #endregion
      
      ["profilemod.vanillaplaybutton.content.heading"] = "Вы уверены?",
      ["profilemod.vanillaplaybutton.content.message"] = "Установлены моды, добавляющие новый контент.\nЗагрузка стандартного сохранения может привести к ошибкам, если позже вы решите запустить игру без модов.\nВы уверены, что хотите продолжить?",
      
      ["profilemod.vanillaplaybutton.beta.heading"] = "Ограничение бета-версии",
      ["profilemod.vanillaplaybutton.beta.message"] = "ProfileMod находится в стадии бета-тестирования.\nЧтобы избежать повреждения данных, загрузка стандартного сохранения отключена.\nПожалуйста, создайте новый профиль.",
      
      ["profilemod.modschanged.heading"]  = "Список модов изменился",
      ["profilemod.modschanged.added"]    = "добавлен",
      ["profilemod.modschanged.removed"]  = "удалён",
      ["profilemod.modschanged.more"]     = "и ещё {0}",
      ["profilemod.modschanged.confirm"]  = "Продолжить",
    });
  } 
}