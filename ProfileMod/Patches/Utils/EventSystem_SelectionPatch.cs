using HarmonyLib;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProfileMod.Patches.Utils;

[HarmonyPatch(typeof(EventSystem))]
// ReSharper disable once InconsistentNaming
public static class EventSystem_SelectionPatch
{
  [HarmonyPatch(nameof(EventSystem.SetSelectedGameObject), typeof(GameObject), typeof(BaseEventData))]
  [HarmonyPostfix]
  private static void Postfix(GameObject selected)
  {
    bool isInput = false;
        
    if (selected != null)
    {
      // Проверка на TMP или Legacy InputField
      isInput = selected.GetComponent<TMP_InputField>() != null || 
                selected.GetComponent<InputField>() != null;
    }
        
    UIInputGuard.SetTyping(isInput);
  }
}