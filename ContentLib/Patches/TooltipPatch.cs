using System.Collections.Generic;
using Battle.StatusEffects;
using ContentLib.Api.Relics;
using ContentLib.Api.StatusEffects;
using HarmonyLib;
using PeglinUI;
using ProfileMod.Component;
using TMPro;
using UnityEngine;

namespace ContentLib.Patches;

[HarmonyPatch(typeof(Tooltip))]
public static class TooltipPatch
{
  private enum TooltipKind
  {
    Relic,
    StatusEffect
  }

  private static void ModNameShowOrHide(Tooltip instance, string? modName, TooltipKind kind)
  {
    if (modName == null)
    {
      if (TooltipExtensions.TryGetValue(instance, out var oldExt))
      {
        oldExt.BackgroundRect.gameObject.SetActive(false);
        oldExt.TextRectObject.gameObject.SetActive(false);
      }
      return;
    }

    if (TooltipAddModInfoIfNeeded(instance, kind, out var extension))
    {
      extension.ModName.text = modName;
      
      float calculatedWidth = (modName.Length * 7f) + 2f;
      if (calculatedWidth < 30f) calculatedWidth = 30f;
      
      extension.BackgroundRect.sizeDelta = new Vector2(calculatedWidth, 32f);
      extension.TextRectObject.sizeDelta = new Vector2(calculatedWidth, 16f);

      extension.BackgroundRect.gameObject.SetActive(true);
      extension.TextRectObject.gameObject.SetActive(true);
    }
  }
  
  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(Relics.Relic))]
  [HarmonyPostfix]
  public static void InitializeRelicPostfix(Tooltip __instance, Relics.Relic relic)
  {
    ModNameShowOrHide(__instance, relic is ModRelic modRelic ? modRelic.Custom.ModName : null, TooltipKind.Relic);
  }

  [HarmonyPatch(nameof(Tooltip.InitializeLocked), typeof(Relics.Relic))]
  [HarmonyPostfix]
  public static void InitializeLockedRelicPostfix(Tooltip __instance, Relics.Relic relic)
  {
    ModNameShowOrHide(__instance, relic is ModRelic modRelic ? modRelic.Custom.ModName : null, TooltipKind.Relic);
  }

  [HarmonyPatch(nameof(Tooltip.Initialize), typeof(StatusEffectType), typeof(bool))]
  [HarmonyPostfix]
  public static void InitializeStatusEffectPostfix(Tooltip __instance, StatusEffectType type, bool isOnPlayer)
  {
    ModNameShowOrHide(__instance, StatusEffectRuntime.TryGet(type, out var statusEffect) ? statusEffect.ModName : null, TooltipKind.StatusEffect);
  }

  private class TooltipExtension
  {
    public TooltipKind Kind { get; init; }
    public RectTransform BackgroundRect { get; init; } = null!;
    public RectTransform TextRectObject { get; init; } = null!;
    public TextMeshProUGUI ModName { get; init; } = null!;
  }
  
  private static readonly Dictionary<Tooltip, TooltipExtension> TooltipExtensions = new();
  
  private static bool TooltipAddModInfoIfNeeded(Tooltip instance, TooltipKind kind, out TooltipExtension extension)
  {
    if (TooltipExtensions.TryGetValue(instance, out extension))
    {
      if (extension.Kind == kind) return true;

      ContentLib.Logger.LogError($"Tooltip for {kind} already exists, but for {extension.Kind}");
      return false;
    }
    
    var tooltipTransform = instance.gameObject.transform;
    
    Vector2 bgPos, textPos;
    if (kind == TooltipKind.StatusEffect)
    {
      bgPos = new Vector2(-5f, -32f);
      textPos = new Vector2(-5f, -16f);
    }
    else
    {
      bgPos = new Vector2(-6f, -20f);
      textPos = new Vector2(-6f, -4f);
    }
    
    var bgObj = new GameObject("ModName_Background");
    var bgRect = bgObj.AddComponent<RectTransform>();
    bgRect.SetParent(tooltipTransform, false);
    bgRect.SetSiblingIndex(0);
    
    var bgImage = bgObj.AddComponent<UnityEngine.UI.Image>();
    // var bgImage = bgObj.AddComponent<ProceduralImage>();
    bgImage.color = new Color(0.12f, 0.1f, 0.08f, 0.8f);
    // bgImage.borderWidth = 0f;
    // bgImage.borderRadius = 12f;

    bgRect.anchorMin = new Vector2(1f, 1f);
    bgRect.anchorMax = new Vector2(1f, 1f);
    bgRect.pivot = new Vector2(1f, 0f); 
    bgRect.anchoredPosition = bgPos;
    bgRect.sizeDelta = new Vector2(60f, 32f);

    var textObj = new GameObject("ModName_Text");
    var textRect = textObj.AddComponent<RectTransform>();
    textRect.SetParent(tooltipTransform, false);
    textRect.SetAsLastSibling();

    textRect.anchorMin = new Vector2(1f, 1f);
    textRect.anchorMax = new Vector2(1f, 1f);
    textRect.pivot = new Vector2(1f, 0f); 
    textRect.anchoredPosition = textPos;
    textRect.sizeDelta = new Vector2(60f, 16f);

    var modNamed = textObj.AddComponent<TextMeshProUGUI>();
    modNamed.fontSize = 11;
    modNamed.alignment = TextAlignmentOptions.Center; 
    modNamed.color = new Color(0.4f, 0.75f, 1f, 1f);
    modNamed.raycastTarget = false; 

    extension = new TooltipExtension 
    { 
      Kind = kind,
      BackgroundRect = bgRect, 
      TextRectObject = textRect,
      ModName = modNamed 
    };
    TooltipExtensions[instance] = extension;
    return true;
  }
}
