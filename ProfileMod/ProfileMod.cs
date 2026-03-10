using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using JetBrains.Annotations;
using Loading;
using ProfileMod.Component;
using ProfileMod.Component.Entry;
using ProfileMod.Systems;
using ProfileMod.Systems.SaveProfile;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProfileMod;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ProfileMod : BaseUnityPlugin
{
  public const string PLUGIN_GUID = "ru.piko.peglin.gameprofile";
  public const string PLUGIN_NAME = "ProfileMod";

  internal new static ManualLogSource Logger;
  private static ProfileMod _instance;
  internal static ProfileMod Instance => _instance;

  public static ProfileModApiImpl Api => ProfileModApi.Instance;
  internal string FolderPath { get; private set; }
  internal string AssetsFolder { get; private set; }

  internal AssetBundle Bundle { get; private set; }

  private void Awake()
  {
    DontDestroyOnLoad(this);
    this.hideFlags = HideFlags.HideAndDontSave;
    _instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
    // Logger.LogInfo($"parent obj: {this.transform.parent.gameObject.name}");

    var harmony = new Harmony(PLUGIN_GUID);
    harmony.PatchAll();

    FolderPath = Path.GetDirectoryName(base.Info.Location);
    if (FolderPath != null) AssetsFolder = Path.Combine(FolderPath, "Assets");
    
    // Загружаем сцены
    AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod_scenes.bundle"));
    // Загружаем ассеты
    Bundle = AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod.bundle"));
  }


  private void Start()
  {
    AbstractEntry.Bootstrap();
    AbstractSaveProfile.Bootstrap();
    CreateProfileManager.Bootstrap();
    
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
  }

  private bool _isProfileSceneLoaded = false;
  private const string MyScene = "Assets/ProfileMod/Scenes/ProfileScene.unity";

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    Logger.LogInfo($"Scene {scene.name} loaded!");
    switch (scene.name)
    {
      case "ProfileScene":
        StartCoroutine(PerformMySceneLoad());
        break;
      case "MainMenu":
        StartCoroutine(PerformMainMenuLoad());
        break;
    }
  }

  private IEnumerator PerformMainMenuLoad()
  {
    yield return null; // Wait for the scene to load

    if (!Api.IsLoadingProfile || Api.CurrentProfile == null) yield break; // Ну мало ли? Хотя это конечно ошибка.

    var mainCanvas = GameObject.Find("MainCanvas");
    var myDisplayPrefab = Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/MainProfileDisplay.prefab");
    if (myDisplayPrefab is null)
    {
      Logger.LogError("Main profile display prefab not find in bundle");
      yield break;
    }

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

    var icon = text.transform.Find("Icon").GetComponent<Image>();
    if (icon is null)
    {
      Logger.LogError("Icon (In ProfileName In Prefab MainProfileDisplay) not found");
      yield break;
    }

    icon.sprite = Api.CurrentProfile.Icon;
    if (icon.sprite is null)
    {
      icon.gameObject.SetActive(false);
    }
  }

  private IEnumerator PerformMySceneLoad()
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