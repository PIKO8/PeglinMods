using System;
using BepInEx.Logging;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Modal;
using ProfileMod.Internal;
using ProfileMod.Systems;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class CanvasManager : MonoBehaviour
{
  private static readonly ManualLogSource Logger = ProfileMod.Logger;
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
    
    var exitButton = _basePanel?.transform.Find("UpControls/ExitGame")?.GetComponent<Button>();
    exitButton?.onClick.AddListener(Application.Quit);
  }

  private bool ModalLoad()
  {
    _modalManager = transform.Find("Modal")?.gameObject.AddComponent<ModalManager>();
    if (_modalManager == null) return false;
    _modalManager.Init();
    _modalManager.Register<ModalDoneVariant>("Done");
    _modalManager.Register<ModalChoiceVariant>("Choice");
    return true;
  }

  private void AddModsLoad()
  {
    var modsButton = _basePanel?.transform.Find("UpControls/ModsList")?.GetComponent<Button>();
    if (modsButton is null)
    {
      Logger.LogError("Can't find ModsList");
      return;
    }
    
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
      profileModVersion.text = "ProfileMod v" + MyPluginInfo.PLUGIN_VERSION;
      if (font is not null) profileModVersion.font = font;
    }
  }
  
  private void ProfilesLoad()
  {
    var contentList = _basePanel?.transform.Find("Scroll View/Viewport/Content")?.gameObject;
    if (contentList is null)
    {
      Logger.LogError("Content list is null");
      return;
    }

    var refPrefab = ProfileMod.Instance.Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/ProfileEntryPrefab.prefab");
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

    var vanillaSprite = ProfileMod.Instance.Bundle.LoadAsset<Sprite>("Assets/ProfileMod/Sprites/Vanilla.png");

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
    data.OnPlay += (p) => { if (p.IsVanilla) VanillaPlayButtonClicked(p); else PlayButtonClicked(p); };
    data.OnInfo += (p) => { if (p.IsVanilla) OnVanillaInfoButtonClicked(p); else OnInfoButtonClicked(p); };
  }

  private void OnVanillaInfoButtonClicked(IReadOnlyProfile profile)
  {
    
  }
  private void OnInfoButtonClicked(IReadOnlyProfile profile) {}

  private void VanillaPlayButtonClicked(IReadOnlyProfile profile)
  {
    if (InternalModsApi.Instance.GlobalContent.Content)
    {
      _modalManager
        ?.BuilderChoice()
        // RU: Вы уверены?
        .Heading("Are you sure?")
        // RU: Установлены моды добавляющие контент. Запуск ванильного сохранения может привести к ошибкам при игре без модов. Вы уверены, что хотите продолжить?
        .Message("Mods that add content are installed. Loading a vanilla save may cause errors when playing without mods. Are you sure you want to continue?")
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

  private void PlayButtonClicked(IReadOnlyProfile profile)
  {
    ProfileFileSystem.EnableProfilePaths(profile);
    ProfileModApi.Instance.LoadProfile(profile);
    Logger.LogInfo($"Loading profile {profile.Name}");
    SceneManager.LoadSceneAsync("PreMainMenu");
    SceneManager.UnloadSceneAsync(this.gameObject.scene);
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