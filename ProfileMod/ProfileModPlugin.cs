using System.Collections;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Loading;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Component;
using ProfileMod.Component.Entry;
using ProfileMod.Internal;
using ProfileMod.Systems;
using ProfileMod.Systems.Backup;
using ProfileMod.Systems.SaveProfile;
using ProfileMod.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace ProfileMod;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ProfileModPlugin : BaseUnityPlugin, IModInfoHolder
{
  public void BuildModInfo(ModInfoBuilder builder)
  {
    builder
      .Authors("PIKO8")
      .LocalizedDescription(b => b
        .English("Choose a profile before entering the main menu. Each profile keeps its own progress, statistics and current run. ProfileMod backs up saves and warns you if plugins have changed since you last played that profile.")
        .Russian("Выберите профиль перед входом в главное меню. У каждого профиля свой прогресс, статистика и текущий забег. ProfileMod создаёт резервные копии сохранений и предупреждает, если с прошлого запуска профиля изменились состав или версии модов.")
        .Build())
      .Tags(ModTag.Library, ModTag.Utility);
  }
  internal new static ManualLogSource Logger { get; private set; } = null!;
  internal static ProfileModPlugin Instance { get; private set; } = null!;

  private void Awake()
  {
    // Keep the BepInEx manager active when Unity loads the first scene.
    // Hiding only this component leaves Start and scene callbacks inactive on fresh installs.
    gameObject.hideFlags |= HideFlags.HideAndDontSave;
    DontDestroyOnLoad(gameObject);
    Instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_NAME} is loaded!");
    // Logger.LogInfo($"parent obj: {this.transform.parent.gameObject.name}");

    var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
    harmony.PatchAll();
    
    InternalLocInit.Init();

    BetaBackupManager.Instance.BackupVanilla();
  }
  
  private void Start()
  {
    ModCatalog.Init();
    SimpleOptions.Instance.Load();
    AbstractEntry.Bootstrap();
    AbstractSaveProfile.Bootstrap();
    ProfileSystem.Bootstrap();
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

  private bool _isProfileSceneLoaded;
  private bool _opening;

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    Logger.LogInfo($"Scene {scene.name} loaded!");
    if (scene.name == "MainMenu") StartCoroutine(PerformMainMenuLoad());
  }

  private IEnumerator PerformMainMenuLoad()
  {
    yield return null;
    if (ProfileModApi.CurrentProfile is not { } profile) yield break;
    var mainCanvas = GameObject.Find("MainCanvas");
    if (mainCanvas != null) ProfileScreen.DisplayCurrent(mainCanvas.transform, profile);
  }

  internal void OpenProfileScene()
  {
    if (_opening) return;
    _opening = true;
    StartCoroutine(PerformProfilesSceneLoad());
  }

  private IEnumerator PerformProfilesSceneLoad()
  {
    // Let plugin Start methods finish registering profiles and mods.
    yield return null;
    var scene = SceneManager.CreateScene("ProfileScene");
    SceneManager.SetActiveScene(scene);
    yield return SceneManager.UnloadSceneAsync("PreMainMenu");

    if (EventSystem.current == null)
      new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

    _isProfileSceneLoaded = true;
    var canvas = Ui.CreateCanvas();
    canvas.gameObject.AddComponent<CanvasManager>();
  }

  public bool IsProfileSceneLoaded() => _isProfileSceneLoaded;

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
