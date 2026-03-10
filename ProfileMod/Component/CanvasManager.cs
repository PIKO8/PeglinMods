using System.Collections;
using System.Collections.Generic;
using BepInEx.Logging;
using ProfileMod.Api.Profile;
using ProfileMod.Systems;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    OtherLoad();
    ProfilesLoad();
  }

  private CreateProfileManager _createProfileManager = null;
  private GameObject _title = null;
  private GameObject _basePanel = null;
  
  private void BaseLoad()
  {
    _title = transform.Find("ChoiceProfileText")?.gameObject;
    _basePanel = transform.Find("BasePanel")?.gameObject;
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
  }

  private void CreateProfileClick()
  {
    if (_createProfileManager == null)
    {
      Logger.LogError("CreateProfileManager is null");
      return;
    }
    _createProfileManager.StartCreateProfile();
    BaseState(false);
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

    var prefab = ProfileMod.Instance.Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/ProfileEntryPrefab.prefab");
    if (prefab is null)
    {
      Logger.LogError("Prefab is null");
      return;
    }

    var pe = prefab.AddComponent<ProfileEntry>();
    pe.Init();

    var vanillaSprite = ProfileMod.Instance.Bundle.LoadAsset<Sprite>("Assets/ProfileMod/Sprites/Vanilla.png");
    if (vanillaSprite is null)
    {
      Logger.LogError("Vanilla sprite is null");
      return;
    }

    _contentList = contentList.transform;
    _prefab = prefab;
    
    CreateProfileEntry(Profile.GetOrCreateVanilla(vanillaSprite));
    // CreateProfileEntry(contentList, prefab, Profile.Create("test", "Test"));
    foreach (var (_, profile) in ProfileModApi.Profiles)
    {
      CreateProfileEntry(profile);
    }
  }

  private Transform _contentList = null;
  private GameObject _prefab = null;
  
  internal void CreateProfileEntry(IReadOnlyProfile profile)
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
    
    if (data.textName == null) Logger.LogError("textName is null");
    data.textName.text = profile.Name;
    
    if (data.icon == null) Logger.LogError("icon is null");
    data.icon.sprite = profile.Icon;
    data.PostInit();
    if (profile.IsVanilla)
    {
      data.playButton.onClick.AddListener(() => VanillaButtonClicked(profile));
    }
    else
    {
      data.playButton.onClick.AddListener(() => PlayButtonClicked(profile));
    }

    data.infoButton.onClick.AddListener(() => { Logger.LogInfo($"Info button ({profile.Name}) clicked!"); });
  }

  private void VanillaButtonClicked(IReadOnlyProfile profile)
  {
    // TODO: Показать уведомление если есть моды добавляющие контент.
    PlayButtonClicked(profile);
  }

  private void PlayButtonClicked(IReadOnlyProfile profile)
  {
    ProfileModApi.Instance.LoadProfile(profile);
    ProfileFileSystem.EnableProfilePaths(profile);
    Logger.LogInfo($"Loading profile {profile.Name}");
    SceneManager.LoadSceneAsync("PreMainMenu");
    SceneManager.UnloadSceneAsync(this.gameObject.scene);
  }
}