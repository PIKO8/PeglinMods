using System;
using DevMod.Patches;
using UnityEngine;

namespace DevMod;

public class DevModMono : MonoBehaviour
{
  
  public static DevModMono Instance => DevMod.Mono;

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
  }
  
  
  
}