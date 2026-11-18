using System.Collections.Generic;
using System.Reflection.Emit;
using Battle.Enemies;
using Battle.StatusEffects;
using HarmonyLib;

namespace ContentLib.Patches.StatusEffects;

// [HarmonyPatch(typeof(Enemy), nameof(Enemy.ResolveStatusEffects))]
// // ReSharper disable once InconsistentNaming
// public static class Enemy_ResolveStatusEffects_Patch
// {
//   public static bool CallEvent(StatusEffect statusEffect, Enemy enemy, ) 
//   
//   public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
//   {
//     // TODO
//   }
//   
// }