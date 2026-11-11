using System;
using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Loading;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Component;
using ProfileMod.Internal;
using ProfileMod.Systems;
using ProfileMod.Systems.Backup;
using ProfileMod.Utils;
using TMPro;
using ToolBox.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProfileMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ProfileModPlugin : BaseUnityPlugin, IModInfoHolder
{
  // public ModInfo ModInfo { get; } = new ModInfo.Content(
  //   new ModContentInfo(lib: true, util: true),
  //   description: "Profile Mode allows you to create different saves with different mods using different profiles.",
  //   authors: ["PIKO8"]
  // );

  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Profile Mode allows you to create different saves with different mods using different profiles.")
        .Russian("Profile Mode позволяет создавать различные сохранения с разными модами, используя отдельные профили.")
        .Build())
      .Tags(ModTag.Library, ModTag.Utility);
  }
  internal new static ManualLogSource Logger { get; private set; } = null!;
  internal static ProfileModPlugin Instance { get; private set; } = null!;

  public static ProfileModApiImpl Api => ProfileModApi.Instance;
  internal string? FolderPath { get; private set; }
  internal string AssetsFolder { get; private set; } = null!;

  internal IRefResource<AssetBundle> Bundle { get; private set; } = null!;

  private void Awake()
  {
    DontDestroyOnLoad(this);
    this.hideFlags = HideFlags.HideAndDontSave;
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_NAME} is loaded!");
    // Logger.LogInfo($"parent obj: {this.transform.parent.gameObject.name}");

    var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
    harmony.PatchAll();
    
    InternalLocInit.Init();

    FolderPath = Path.GetDirectoryName(base.Info.Location);
    if (FolderPath != null) AssetsFolder = Path.Combine(FolderPath, "Assets");
    
    // Загружаем сцены
    // Load scenes
    AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod_scenes.bundle"));
    // Загружаем ассеты
    // Load asset bundle
    Bundle = RefCountedResource.Static(/*() => */AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod.bundle")));
    
    // Вызов бекапа
    // Backup call
    BetaBackupManager.Instance.BackupVanilla();
  }
  
  private event Action? OnProfileSceneUnloaded;
  private event Action? OnDisableEvent;
  
  private void Start()
  {
    InternalModsApi.Instance.Init();
    SimpleOptions.Instance.Load();
    Api.Bootstrap();
  }
  
  private void OnEnable()
  {
    SceneManager.sceneLoaded += OnSceneLoaded;
  }
  private void OnDestroy()
  {
    SceneManager.sceneLoaded -= OnSceneLoaded;
  }

  private void OnDisable()
  {
    SceneManager.sceneLoaded -= OnSceneLoaded;
    OnDisableEvent?.Invoke();
  }

  private bool _isProfileSceneLoaded = false;
  private const string MyScene = "Assets/ProfileMod/Scenes/ProfileScene.unity";

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    Logger.LogInfo($"Scene {scene.name} loaded!");
    switch (scene.name)
    {
      case "ProfileScene":
        StartCoroutine(PerformProfilesSceneLoad());
        break;
      case "MainMenu":
        StartCoroutine(PerformMainMenuLoad());
        break;
    }
  }

  private IEnumerator PerformMainMenuLoad()
  {
    OnProfileSceneUnloaded?.Invoke();
    yield return null; // Wait for the scene to load

    if (!Api.IsLoadingProfile || Api.CurrentProfile == null) yield break; // Ну мало ли? Хотя это конечно ошибка.
    
    var mainCanvas = GameObject.Find("MainCanvas");
    var refMyDisplayPrefab = Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/MainProfileDisplay.prefab");
    var isClear = false;
    void ClearPrefab()
    {
      if (isClear) return;
      isClear = true;
      refMyDisplayPrefab.Release();
    }
    OnDisableEvent += ClearPrefab;
    var myDisplayPrefab = refMyDisplayPrefab.Acquire();

    var obj = Instantiate(myDisplayPrefab, mainCanvas.transform);
    obj.GetComponent<RectTransform>().localScale = Vector3.one * 0.3f;
    var text = obj.transform.Find("ProfileName").GetComponent<TextMeshProUGUI>();
    if (text is null)
    {
      Logger.LogError("Text (ProfileName In Prefab MainProfileDisplay) not found");
      yield break;
    }

    text.text = Api.CurrentProfile.Name;
    var font = UiUtils.GetFont();
    if (font is not null) text.font = font;

    var icon = text.transform.Find("Icon");
    if (icon is null)
    {
      Logger.LogError("Icon (In ProfileName In Prefab MainProfileDisplay) not found");
      yield break;
    }

    var refIcon = Api.CurrentProfile.RefIcon;
    if (refIcon is null)
    {
      icon.gameObject.SetActive(false);
      yield break;
    }
    var refImage = icon.gameObject.AddComponent<RefImage>();

    void DisableImage(RefImage image) => image.enabled = false;
    void EnableImage(RefImage image) => image.enabled = true;
    
    refImage.OnRelease += DisableImage;
    refImage.OnAcquire += EnableImage;
    refImage.SetResource(refIcon);
  }

  private IEnumerator PerformProfilesSceneLoad()
  {
    yield return new WaitForSeconds(0.8f); // Wait for the scene to load
    
    SceneManager.UnloadSceneAsync("PreMainMenu"); // Unload PreMainMenu
    
    _isProfileSceneLoaded = true;
    
    var canvas = GameObject.Find("ProfileSceneCanvas");
    canvas.AddComponent<CanvasManager>();
  }

  internal void OpenProfileScene()
  {
    SceneManager.LoadScene(MyScene, LoadSceneMode.Additive);
    // SceneManager.UnloadSceneAsync("PreMainMenu");
  }

  public bool IsProfileSceneLoaded() => _isProfileSceneLoaded;
  // public bool IsProfileSceneLoaded() => true;

  [HarmonyPatch(typeof(MainMenuInit))]
  public static class MainMenuInitPatch
  {
    [HarmonyPrefix]
    [HarmonyPatch("Start")]
    public static bool Start_Prefix(ref MainMenuInit __instance)
    {
      if (Instance.IsProfileSceneLoaded()) return true;
      Instance.OpenProfileScene();
      return false;
    }
  }

  [HarmonyPatch(typeof(PeglinSceneLoader))]
  public static class PeglinSceneLoaderPatch
  {
    [HarmonyPrefix]
    [HarmonyPatch("OnEnable")]
    public static bool OnEnable_Prefix(ref PeglinSceneLoader __instance)
    {
      if (Instance.IsProfileSceneLoaded()) return true;
      Destroy(__instance);
      return false;
    }
  }

  [HarmonyPatch(typeof(AssetLoading))]
  public static class AssetLoadingPatch
  {
    [HarmonyPrefix]
    [HarmonyPatch("OnEnable")]
    public static bool OnEnable_Prefix(ref AssetLoading __instance)
    {
      if (Instance.IsProfileSceneLoaded()) return true;
      Destroy(__instance);
      return false;
    }
  }
}