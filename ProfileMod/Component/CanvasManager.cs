using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.MiniLang;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Modal;
using ProfileMod.Data;
using ProfileMod.Internal;
using ProfileMod.Systems;
using ProfileMod.Systems.Backup;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class CanvasManager : MonoBehaviour
{
  private static readonly ManualLogSource Logger = ProfileModPlugin.Logger;
  public static CanvasManager Instance { get; private set; }

  public void Awake()
  {
    Instance = this;
    BaseLoad();
    VersionLoad();
    AddProfileLoad();
    AddModsLoad();
    ModalLoad();
    OtherLoad();
    ProfilesLoad();
    SelectLanguage();
    Logger.LogInfo("Profile selection initialized.");
  }

  private event Action? OnDisableEvent;
  private void OnDisable() => OnDisableEvent?.Invoke();

  public NonWindowClickManager? NonWindowClickManager { get; private set; } = null!;
  private CreateProfileManager? _createProfileManager = null;
  private ModsListManager? _modsListManager = null;
  private GameObject? _title = null;
  private GameObject? _basePanel = null;
  private ModalManager? _modalManager = null;

  public ModalManager ModalManager => _modalManager!;

  private void BaseLoad()
  {
    _title = transform.Find("ChoiceProfileText")?.gameObject;
    MiniLocalizedText.AddToGameObject(_title);
    _basePanel = transform.Find("BasePanel")?.gameObject;

    NonWindowClickManager = transform.Find("NonWindow")?.gameObject.AddComponent<NonWindowClickManager>();
  }

  public void BaseState(bool state)
  {
    _title?.SetActive(state);
    _basePanel?.SetActive(state);
  }

  private void OtherLoad()
  {
    var openFolderButton = _basePanel?.transform.Find("UpControls/OpenFolder")?.GetComponent<Button>();
    openFolderButton?.onClick.AddListener(ProfileFileSystem.OpenFolder);
    MiniLocalizedText.AddToButton(openFolderButton);

    var exitButton = _basePanel?.transform.Find("UpControls/ExitGame")?.GetComponent<Button>();
    exitButton?.onClick.AddListener(Application.Quit);
    MiniLocalizedText.AddToButton(exitButton);
  }

  private bool ModalLoad()
  {
    _modalManager = transform.Find("Modal")?.gameObject.AddComponent<ModalManager>();
    if (_modalManager == null) return false;
    _modalManager.Init();
    _modalManager.Register<ModalDoneVariant>("Done");
    _modalManager.Register<ModalChoiceVariant>("Choice");
    _modalManager.Register<ModalDropdownVariant>("Dropdown");
    return true;
  }

  public void SelectLanguage(bool force = false)
  {
    if (!force && SimpleOptions.Instance.Lang != null)
      return;

    var codes = MiniLocalization.Languages.ToArray();

    if (codes.Length == 0)
      return;

    var labels = codes
      .Select(code => MiniLocalization.TryGetTranslation(code, "lang", out var label) ? label : code)
      .ToArray();

    var savedLang = SimpleOptions.Instance.Lang ?? MiniLocalization.DefaultLanguage;

    var selected = FindIndexIgnoreCase(codes, savedLang);

    if (selected < 0)
      selected = FindIndexIgnoreCase(labels, savedLang);

    if (selected < 0)
      selected = FindIndexIgnoreCase(codes, MiniLocalization.DefaultLanguage);

    if (selected < 0)
      selected = 0;

    ModalManager.Instance
      .BuilderDropdown()
      .Heading("Select a language")
      .Options(labels)
      .OnDropdown(i =>
      {
        selected = i;
        MiniLocalization.SetLanguage(codes[i]);
      })
      .Value(selected)
      .OnOk(() =>
      {
        var code = codes[selected];

        MiniLocalization.SetLanguage(code);

        SimpleOptions.Instance.Lang = code;
        SimpleOptions.Instance.Save();

        ModalManager.Hide();
      })
      .Show();
  }

  private static int FindIndexIgnoreCase(string[] values, string? search)
  {
    if (string.IsNullOrEmpty(search))
      return -1;

    return Array.FindIndex(values, x => string.Equals(x, search, StringComparison.OrdinalIgnoreCase));
  }

  private void AddModsLoad()
  {
    var modsButton = _basePanel?.transform.Find("UpControls/ModsList")?.GetComponent<Button>();
    if (modsButton is null)
    {
      Logger.LogError("Can't find ModsList");
      return;
    }

    MiniLocalizedText.AddToButton(modsButton);

    var modal = transform.Find("ModsListModal")?.gameObject;
    if (modal is null)
    {
      Logger.LogError("Can't find ModsListModal");
      return;
    }

    modsButton.onClick.AddListener(ModsListClick);
    _modsListManager = modal.AddComponent<ModsListManager>();
    _modsListManager.Init(this);
    return;

    void ModsListClick()
    {
      if (_modsListManager == null)
      {
        Logger.LogError("ModsListManager is null");
        return;
      }

      _modsListManager.Open();
      BaseState(false);
    }
  }

  private void AddProfileLoad()
  {
    var createButton = _basePanel?.transform.Find("UpControls/CreateProfile")?.GetComponent<Button>();
    if (createButton is null)
    {
      Logger.LogError("Can't find CreateProfile");
      return;
    }

    MiniLocalizedText.AddToButton(createButton);

    var createProfileModal = transform.Find("CreateProfileModal")?.gameObject;
    if (createProfileModal is null)
    {
      Logger.LogError("Can't find CreateProfileModal");
      return;
    }

    createButton.onClick.AddListener(CreateProfileClick);
    _createProfileManager = createProfileModal.AddComponent<CreateProfileManager>();
    _createProfileManager.Init(this);
    return;

    void CreateProfileClick()
    {
      if (_createProfileManager == null)
      {
        Logger.LogError("CreateProfileManager is null");
        return;
      }

      _createProfileManager.StartCreateProfile();
      BaseState(false);
    }
  }

  private void VersionLoad()
  {
    var font = UiUtils.GetFont();

    var gameVersion = transform.Find("TextGameVersion")?.GetComponent<TextMeshProUGUI>();
    if (gameVersion is not null)
    {
      gameVersion.text = "Peglin v" + Application.version;
      if (font is not null) gameVersion.font = font;
    }

    var profileModVersion = transform.Find("TextModVersion")?.GetComponent<TextMeshProUGUI>();
    if (profileModVersion is not null)
    {
      profileModVersion.text = "ProfileMod v" + MyPluginInfo.PLUGIN_VERSION + (ProfileModApi.IsBeta ? " (Beta)" : "");
      if (font is not null) profileModVersion.font = font;
    }

    transform.Find("Lang").gameObject.AddComponent<ChangeLanguage>();
  }

  private void ProfilesLoad()
  {
    var contentList = _basePanel?.transform.Find("Scroll View/Viewport/Content")?.gameObject;
    if (contentList is null)
    {
      Logger.LogError("Content list is null");
      return;
    }

    var refPrefab =
      ProfileModPlugin.Instance.Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/ProfileEntryPrefab.prefab");
    var isClean = false;

    void ClearPrefab()
    {
      if (isClean) return;
      isClean = true;
      refPrefab.Release();
    }

    var prefab = refPrefab.Acquire();
    OnDisableEvent += ClearPrefab;

    var pe = prefab.AddComponent<ProfileEntry>();
    pe.Init();

    var vanillaSprite = ProfileModPlugin.Instance.Bundle.LoadAsset<Sprite>("Assets/ProfileMod/Sprites/Vanilla.png");

    _contentList = contentList.transform;
    _prefab = prefab;

    CreateProfileEntry(Profile.GetOrCreateVanilla(vanillaSprite));
    // CreateProfileEntry(contentList, prefab, Profile.Create("test", "Test"));
    foreach (var (_, profile) in ProfileModApi.Profiles)
    {
      CreateProfileEntry(profile);
    }
  }

  private Transform _contentList = null!;
  private GameObject _prefab = null!;

  internal void CreateProfileEntry(IReadOnlyProfile? profile)
  {
    if (profile == null)
    {
      Logger.LogError("CreateProfileEntry: profile is null");
      return;
    }

    if (_prefab == null || _contentList == null)
    {
      Logger.LogError("CreateProfileEntry: _prefab or _contentList is null");
      return;
    }

    var obj = Instantiate(_prefab, _contentList);
    var data = obj.GetComponent<ProfileEntry>();

    if (data == null)
    {
      Logger.LogError("CreateProfileEntry: ProfileEntry component not found on instantiated object");
      Destroy(obj);
      return;
    }

    data.Load(profile);
    data.OnPlay += p =>
    {
      if (p.IsVanilla) VanillaPlayButtonClicked(p);
      else PlayButtonClicked(p);
    };
    data.OnInfo += p =>
    {
      if (p.IsVanilla) OnVanillaInfoButtonClicked(p);
      else OnInfoButtonClicked(p);
    };
  }

  private void OnVanillaInfoButtonClicked(IReadOnlyProfile profile)
  {
    ModalManager.Instance
      .BuilderDone()
      .Heading(profile.Name)
      //.Message() // TODO
      .OnDone(() => ModalManager.Hide())
      .Show();
  }

  private void OnInfoButtonClicked(IReadOnlyProfile profile)
  {
    if (profile.Type == null) return;
    var type = ProfileSystem.GetProfileType(profile.Type);
    if (type == null) return;
    try
    {
      type.OnInfoButtonClicked(profile);
    }
    catch (Exception e)
    {
      ProfileModPlugin.Logger.LogError("Info error for profile '" + profile.Type + "'.");
      ProfileModPlugin.Logger.LogError(e);
      ModalManager.Instance
        .BuilderDone()
        .Heading("Info error for profile '" + profile.Type + "'")
        .Message(e.Message)
        .OnDone(() => ModalManager.Hide())
        .Show();
    }
  }

  private void VanillaPlayButtonClicked(IReadOnlyProfile profile)
  {
    if (ProfileModApi.IsBeta)
    {
      _modalManager
        ?.BuilderDone()
        .Localized("profilemod.vanillaplaybutton.beta")
        .OnDone(() => ModalManager.Hide())
        .Show()
        ;
    }
    else if (ModCatalog.GlobalContent.Has(ModTag.Content))
    {
      _modalManager
        ?.BuilderChoice()
        .Localized("profilemod.vanillaplaybutton.content")
        .OnCancel(() => ModalManager.Hide())
        .OnConfirm(() => PlayButtonClicked(profile))
        .Configure(v => v.SetConfirmLabel("Confirm"))
        .Show();
    }
    else
    {
      PlayButtonClicked(profile);
    }
  }

  private const int MaxChangesToShow = 10;

  private void PlayButtonClicked(IReadOnlyProfile profile)
  {
    var previousModList = ProfileFileSystem.LoadPreviousModsListFromProfile(profile.DirectoryPath!);

    if (previousModList != null)
    {
      var currentModList = ProfileFileSystem.GenerateModsList();
      var changes = currentModList.DiffFrom(previousModList);

      if (changes.Count > 0)
      {
        ShowModChangesDialog(profile, changes);
        return;
      }
    }

    LoadProfile(profile);
  }

  private void ShowModChangesDialog(IReadOnlyProfile profile, IReadOnlyList<ModChange> changes)
  {
    var shown = changes.Take(MaxChangesToShow).Select(FormatModChange).ToList();

    if (changes.Count > MaxChangesToShow)
    {
      var moreFmt = MiniLocalizedText.BuildPlaceholder(
        "profilemod.modschanged.more", "and {0} more");
      shown.Add($"<color=#888888>{string.Format(moreFmt, changes.Count - MaxChangesToShow)}</color>");
    }

    var message = string.Join("\n", shown);

    Logger.LogInfo($"Mods changed for profile '{profile.Name}':\n" +
                   string.Join("\n", changes.Select(FormatModChangePlain)));

    _modalManager
      ?.BuilderChoice()
      .Heading(MiniLocalizedText.BuildPlaceholder(
        "profilemod.modschanged.heading", "Mods have changed"))
      .Message(message)
      .OnCancel(() => ModalManager.Hide())
      .OnConfirm(() =>
      {
        ModalManager.Hide();
        LoadProfile(profile);
      })
      .Configure(v => v.SetConfirmLabel(
        MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.confirm", "Continue")))
      .Show();
  }

  private static string FormatModChange(ModChange c)
  {
    var removed = MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.removed", "removed");
    var added = MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.added", "added");

    return c.Type switch
    {
      ModChangeType.Added =>
        $"<color=#66BB6A>+ {c.Name} {c.NewVersion} ({added})</color>",
      ModChangeType.Removed =>
        $"<color=#EF5350>- {c.Name} {c.OldVersion} ({removed})</color>",
      ModChangeType.Updated =>
        $"<color=#FFA726>~ {c.Name} {c.OldVersion} → {c.NewVersion}</color>",
      _ => string.Empty,
    };
  }

  private static string FormatModChangePlain(ModChange c) => c.Type switch
  {
    ModChangeType.Added => $"+ {c.Name} {c.NewVersion}",
    ModChangeType.Removed => $"- {c.Name} {c.OldVersion}",
    ModChangeType.Updated => $"~ {c.Name} {c.OldVersion} -> {c.NewVersion}",
    _ => string.Empty,
  };

  private void LoadProfile(IReadOnlyProfile profile)
  {
    ProfileFileSystem.EnableProfilePaths(profile);
    ProfileSystem.LoadProfile(profile);
    Logger.LogInfo($"Loading profile {profile.Name}");
    ProfileFileSystem.SaveModsListToProfile(profile.DirectoryPath!);
    BetaBackupManager.Instance.BackupProfile(profile.DirectoryPath);
    SceneManager.LoadSceneAsync("PreMainMenu", LoadSceneMode.Single);
  }
}

public class NonWindowClickManager : MonoBehaviour
{
  private Button? _button;

  public event Action? OnClick;

  private void Start()
  {
    _button = GetComponent<Button>();
    _button.onClick.AddListener(() => OnClick?.Invoke());
  }
}
