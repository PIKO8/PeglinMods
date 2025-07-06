using System;
using DevMod.Patches;
using UnityEngine;

namespace DevMod;

public class DevModMono : MonoBehaviour
{
  
  public static DevModMono Instance => DevMod.Mono;
  
  public static bool IsTooltipDubug { get; private set; } = false;

  public void Update()
  {
    if (Input.GetKeyDown(KeyCode.H))
    {
      LoadoutIconPatch.UnlockSelected();
    }
    if (Input.GetKeyDown(KeyCode.J))
    {
      LoadoutIconPatch.LockSelected();
    }

    if (Input.GetKeyDown(KeyCode.K))
    {
      IsTooltipDubug = !IsTooltipDubug;
    }
  }
  
  
  
}