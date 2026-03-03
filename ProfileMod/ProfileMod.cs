using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using JetBrains.Annotations;
using Loading;
using ProfileMod.Component;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProfileMod;

[BepInPlugin(ProfileMod.PLUGIN_GUID, ProfileMod.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class ProfileMod : BaseUnityPlugin
{
  public const string PLUGIN_GUID = "ru.piko.peglin.gameprofile";
  public const string PLUGIN_NAME = "ProfileMod";

  internal static new ManualLogSource Logger;
  private static ProfileMod _instance;
  internal static ProfileMod Instance => _instance;

  public static ProfileModApi Api => ProfileModApi.Instance;
  internal string FolderPath { get; private set; }
  internal string AssetsFolder { get; private set; }

  private AssetBundle _bundle;

  private void Awake()
  {
    DontDestroyOnLoad(this);
    _instance = this;
    // Plugin startup logic
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {ProfileMod.PLUGIN_GUID} is loaded!");
    // Logger.LogInfo($"parent obj: {this.transform.parent.gameObject.name}");

    var harmony = new Harmony(PLUGIN_GUID);
    harmony.PatchAll();

    FolderPath = Path.GetDirectoryName(base.Info.Location);
    if (FolderPath != null) AssetsFolder = Path.Combine(FolderPath, "Assets");

    // Загружаем сцены
    AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod_scenes.bundle"));
    // Загружаем ассеты
    _bundle = AssetBundle.LoadFromFile(Path.Combine(AssetsFolder, "profile_mod.bundle"));

  }


  private void OnEnable()
  {
    SceneManager.sceneLoaded += OnSceneLoaded;
  }
  private void OnDestroy()
  {
    SceneManager.sceneLoaded -= OnSceneLoaded;
    Logger.LogError("Don't unload me!");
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

  private TMP_FontAsset _font;
  private bool _isFontLoaded;

  [CanBeNull]
  public TMP_FontAsset GetFont()
  {
    if (_isFontLoaded) return _font;
    _font = Resources.Load<TMP_FontAsset>("Silver SDF-lfs");
    _isFontLoaded = true;
    return _font;
  }

  private IEnumerator PerformMainMenuLoad()
  {
    yield return null; // Wait for the scene to load

    if (!Api.IsLoadingProfile || Api.CurrentProfile == null) yield break; // Ну мало ли? Хотя это конечно ошибка.

    var mainCanvas = GameObject.Find("MainCanvas");
    var myDisplayPrefab = _bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/MainProfileDisplay.prefab");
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
    var font = GetFont();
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
    // var obj = GameObject.Find("VanillaButton");
    // var button = obj.GetComponent<Button>();
    // button?.onClick?.AddListener(VanillaButtonClicked);

    var font = GetFont();

    var gameVersion = GameObject.Find("TextGameVersion")?.GetComponent<TextMeshProUGUI>();
    if (gameVersion is not null)
    {
      gameVersion.text = "Peglin v" + Application.version;
      if (font is not null) gameVersion.font = font;
    }

    var profileModVersion = GameObject.Find("TextModVersion")?.GetComponent<TextMeshProUGUI>();
    if (profileModVersion is not null)
    {
      profileModVersion.text = "ProfileMod v" + MyPluginInfo.PLUGIN_VERSION;
      if (font is not null) profileModVersion.font = font;
    }

    var contentList = GameObject.Find("Content");
    if (contentList is null)
    {
      Logger.LogError("Content list is null");
      yield break;
    }

    var prefab = _bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/ProfileEntryPrefab.prefab");
    if (prefab is null)
    {
      Logger.LogError("Prefab is null");
      yield break;
    }

    prefab.AddComponent<ProfileEntry>();

    var vanillaSprite = _bundle.LoadAsset<Sprite>("Assets/ProfileMod/Sprites/Vanilla.png");
    if (vanillaSprite is null)
    {
      Logger.LogError("Vanilla sprite is null");
      yield break;
    }

    CreateProfileEntry(contentList, prefab, Profile.GetOrCreateVanilla(vanillaSprite));
    CreateProfileEntry(contentList, prefab, Profile.Create("test", "Test"));
  }

  private void CreateProfileEntry(GameObject parent, GameObject prefab, Profile profile)
  {
    var obj = Instantiate(prefab, parent.transform);
    var data = obj.GetComponent<ProfileEntry>();
    data.textName.text = profile.Name;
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

    data.infoButton.onClick.AddListener(() => { Logger.LogInfo($"Info button ({name}) clicked!"); });
  }

  private void VanillaButtonClicked(Profile profile)
  {
    // TODO: Показать уведомление если есть моды добавляющие контент.
    PlayButtonClicked(profile);
  }

  private void PlayButtonClicked(Profile profile)
  {
    Api.LoadProfile(profile);
    Logger.LogInfo($"Loading profile {name}");
    SceneManager.LoadSceneAsync("PreMainMenu");
    SceneManager.UnloadSceneAsync(MyScene);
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
      if (ProfileMod.Instance.IsProfileSceneLoaded()) return true;
      ProfileMod.Instance.OpenProfileScene();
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
      if (ProfileMod.Instance.IsProfileSceneLoaded()) return true;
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
      if (ProfileMod.Instance.IsProfileSceneLoaded()) return true;
      Destroy(__instance);
      return false;
    }
  }

  // [HarmonyPatch]
  // public static class MonoBehaviourFinder
  // {
  //   static IEnumerable<MethodBase> TargetMethods()
  //   {
  //     // Получаем все сборки
  //     var assemblies = AppDomain.CurrentDomain.GetAssemblies();
  //
  //     foreach (var assembly in assemblies)
  //     {
  //       // Пропускаем системные сборки для оптимизации
  //       if (assembly.FullName.StartsWith("System") ||
  //           assembly.FullName.StartsWith("Microsoft") ||
  //           assembly.FullName.StartsWith("Unity") ||
  //           assembly.FullName.Contains("BepInEx") ||
  //           assembly.FullName.Contains("Harmony"))
  //         continue;
  //
  //       var list = new List<MethodBase>();
  //       try
  //       {
  //         var types = assembly.GetTypes();
  //         foreach (var type in types)
  //         {
  //           // Ищем только MonoBehaviour и его наследников
  //           if (IsValidMonoBehaviour(type))
  //           {
  //             AddSafeMethods(list, type, assembly);
  //           }
  //         }
  //       }
  //       catch (Exception ex)
  //       {
  //         ProfileMod.Logger.LogWarning($"Не удалось проанализировать сборку {assembly.FullName}: {ex.Message}");
  //         continue;
  //       }
  //       foreach (var method in list) yield return method;
  //     }
  //   }
  //
  //   private static MethodBase GetSafeMethod(Type type, string methodName)
  //   {
  //     try
  //     {
  //       var method = type.GetMethod(methodName, 
  //         BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly);
  //           
  //       if (method == null) return null;
  //           
  //       // Дополнительные проверки для безопасности
  //       return !method.IsAbstract && 
  //              !method.ContainsGenericParameters &&
  //              !method.IsGenericMethod &&
  //              method.DeclaringType == type ? method : null;
  //     }
  //     catch
  //     {
  //       return null;
  //     }
  //   }
  //   
  //   private static void AddSafeMethods(List<MethodBase> methods, Type type, Assembly assembly)
  //   {
  //     try
  //     {
  //       var methodNames = new[] { "Awake", "Start", "OnEnable" };
  //           
  //       foreach (var methodName in methodNames)
  //       {
  //         var method = GetSafeMethod(type, methodName);
  //         if (method != null)
  //         {
  //           methods.Add(method);
  //         }
  //       }
  //     }
  //     catch (Exception ex)
  //     {
  //       ProfileMod.Logger.LogWarning($"Не удалось проанализировать сборку {assembly.FullName}: {ex.Message}");
  //     }
  //   }
  //   
  //   private static bool IsValidMonoBehaviour(Type type)
  //   {
  //     try
  //     {
  //       return type.IsSubclassOf(typeof(MonoBehaviour)) && 
  //              !type.IsAbstract && 
  //              !type.IsGenericType &&
  //              !type.ContainsGenericParameters &&
  //              type.IsClass;
  //     }
  //     catch
  //     {
  //       return false;
  //     }
  //   }
  //
  //   [HarmonyPrefix]
  //   public static void LogComponent(MethodBase __originalMethod, object __instance)
  //   {
  //     if (__instance is MonoBehaviour monoBehaviour)
  //     {
  //       var nameObj = monoBehaviour.gameObject.name;
  //       var componentName = monoBehaviour.GetType().Name;
  //       var methodName = __originalMethod.Name;
  //       ProfileMod.Logger.LogInfo($"{methodName} - {nameObj} ({componentName})");
  //     }
  //   }
  // }
}