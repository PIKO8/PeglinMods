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
      #region panel
      ["profilemod.panel.choice_profile"] = "Choosing a profile",
      ["profilemod.panel.createprofile"] = "Create Profile",
      ["profilemod.panel.open_folder"] = "Open Folder",
      ["profilemod.panel.mods_list"] = "Mods",
      ["profilemod.panel.exit"] = "Exit",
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
      ["profilemod.modlist.entry.content_marker"] = "Content Marker",
      ["profilemod.modlist.entry.content_markers"] = "Content Markers",
      #endregion

      #region mod_info
      ["profilemod.modinfo.tag.content"] = "Content",
      ["profilemod.modinfo.tag.util"] = "Util",
      ["profilemod.modinfo.tag.lib"] = "Lib",
      ["profilemod.modinfo.tag.dev"] = "Dev",
      ["profilemod.modinfo.tag.qol"] = "QoL",
      
      ["profilemod.modinfo.balance.label"] = "Balance impact",
      ["profilemod.modinfo.balance.none"] = "None",
      ["profilemod.modinfo.balance.potential"] = "Potential",
      ["profilemod.modinfo.balance.onuse"] = "On use",
      ["profilemod.modinfo.balance.passive"] = "Passive",
      ["profilemod.modinfo.balance.unknown"] = "Unknown",
      #endregion
    });
    MiniLocalization.AddTranslations("ru", new Dictionary<string, string>()
    {
      ["lang"] = "Русский",
      #region panel
      ["profilemod.panel.choice_profile"] = "Выбор профиля",
      ["profilemod.panel.createprofile"] = "Создать профиль",
      ["profilemod.panel.open_folder"] = "Открыть папку",
      ["profilemod.panel.mods_list"] = "Моды",
      ["profilemod.panel.exit"] = "Выйти",
      #endregion
      
      #region createprofile
      ["profilemod.createprofile.simple.name"] = "Название",
      ["profilemod.createprofile.simple.id"] = "Идентификатор",
      ["profilemod.createprofile.simple.copy_base"] = "Копировать стандартное сохранение",
      ["profilemod.createprofile.simple.can_unlock_achievements"] = "Разрешить разблокировку достижений",
      ["profilemod.createprofile.simple.warn.id_exists"] = "Профиль с идентификатором '{0}' уже существует. Индекс обновлен. \\nПовторно нажмите «Создать» для создания нового профиля",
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
      ["profilemod.modlist.entry.content_marker"] = "Маркер контента",
      ["profilemod.modlist.entry.content_markers"] = "Маркеры контента",
      #endregion
      
      #region mod_info
      ["profilemod.modinfo.tag.content"] = "Контент",
      ["profilemod.modinfo.tag.util"] = "Утилита",
      ["profilemod.modinfo.tag.lib"] = "Библиотека",
      ["profilemod.modinfo.tag.dev"] = "Для разработчиков",
      ["profilemod.modinfo.tag.qol"] = "Удобство",
      
      ["profilemod.modinfo.balance.label"] = "Влияние на баланс",
      ["profilemod.modinfo.balance.none"] = "Отсутствует",
      ["profilemod.modinfo.balance.potential"] = "Потенциальное",
      ["profilemod.modinfo.balance.onuse"] = "При использовании",
      ["profilemod.modinfo.balance.passive"] = "Пассивное",
      ["profilemod.modinfo.balance.unknown"] = "Неизвестно",
      #endregion
    });
  } 
}