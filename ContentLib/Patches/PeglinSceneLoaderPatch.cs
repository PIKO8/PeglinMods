using System;
using ContentLib.Api;
using HarmonyLib;
using Loading;
using UnityEngine.SceneManagement;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(PeglinSceneLoader))]
public static class PeglinSceneLoaderPatch
{
  public static bool IsMainMenu { get; private set; }

  [HarmonyPrefix]
  [
    HarmonyPatch(nameof(PeglinSceneLoader.LoadScene),
      new Type[] { typeof(PeglinSceneLoader.Scene), typeof(LoadSceneMode), typeof(bool), typeof(float) })
  ]
  private static void LoadScenePrefix(PeglinSceneLoader.Scene scene)
  {
    if (!IsMainMenu && scene <= PeglinSceneLoader.Scene.POST_MAIN_MENU)
    {
      IsMainMenu = true;
      ContentApi.InvokeMainEnable();
    }
    else if (IsMainMenu && scene > PeglinSceneLoader.Scene.POST_MAIN_MENU)
    {
      IsMainMenu = false;
      ContentApi.InvokeGameEnable();
    }
  }
}