using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using global::Relics;
using UnityEngine;

namespace ContentLib.Api.Relics;

/// <summary>Extension accessors for owned relics on a <see cref="RelicManager"/>.</summary>
public static class RelicManagerExtensions
{
    /// <summary>Live reference to the owned relics dictionary.</summary>
    /// <exception cref="ArgumentNullException">If <paramref name="manager"/> is null.</exception>
    /// <exception cref="InvalidOperationException">If the backing field could not be read.</exception>
    public static Dictionary<RelicEffect, Relic> GetOwnedRelics(this RelicManager manager)
    {
        if (manager == null) throw new ArgumentNullException(nameof(manager));
        return InternalReflections.GetOwnedRelics(manager)
            ?? throw new InvalidOperationException(
                "[RelicManagerAccess] Owned relics unavailable (field missing or reflection failed)");
    }

    /// <summary>Non-throwing variant of <see cref="GetOwnedRelics"/>.</summary>
    public static bool TryGetOwnedRelics(this RelicManager manager,
                                         out Dictionary<RelicEffect, Relic>? relics)
    {
        relics = InternalReflections.GetOwnedRelics(manager);
        return relics != null;
    }

    /// <summary>Safe copy — can be read or mutated without affecting game state.</summary>
    public static IReadOnlyDictionary<RelicEffect, Relic> GetOwnedRelicsSnapshot(this RelicManager manager)
        => InternalReflections.GetOwnedRelicsSnapshot(manager);

    /// <summary>Whether the effect is currently owned by the player.</summary>
    public static bool IsOwned(this RelicManager manager, RelicEffect effect)
        => InternalReflections.TryGetOwnedRelic(manager, effect, out _);

    /// <summary>Try to get a specific relic by its effect.</summary>
    public static bool TryGetOwnedRelic(this RelicManager manager, RelicEffect effect, out Relic? relic)
        => InternalReflections.TryGetOwnedRelic(manager, effect, out relic);

    /// <summary>Number of owned relics (0 if access is unavailable).</summary>
    public static int OwnedRelicCount(this RelicManager manager)
        => InternalReflections.GetOwnedRelics(manager)?.Count ?? 0;

    // ---------- Hidden reflection layer ----------

    [SuppressMessage("ReSharper", "MemberHidesStaticFromOuterClass")]
    internal static class InternalReflections
    {
        private const string OwnedRelicsFieldName = "_ownedRelics";

        private static readonly FieldInfo? OwnedRelicsField = typeof(RelicManager)
            .GetField(OwnedRelicsFieldName, BindingFlags.NonPublic | BindingFlags.Instance);

        static InternalReflections()
        {
            // Fail loudly if the field was renamed in a newer game build.
            if (OwnedRelicsField == null)
                Debug.LogError(
                    $"[RelicManagerAccess] Field {nameof(RelicManager)}.{OwnedRelicsFieldName} not found — " +
                    "the game version probably changed.");
        }

        public static Dictionary<RelicEffect, Relic>? GetOwnedRelics(RelicManager manager)
        {
            if (manager == null || OwnedRelicsField == null) return null;
            try
            {
                return (Dictionary<RelicEffect, Relic>)OwnedRelicsField.GetValue(manager);
            }
            catch (Exception e)
            {
                Debug.LogError($"[RelicManagerAccess] GetOwnedRelics: {e}");
                return null;
            }
        }

        public static IReadOnlyDictionary<RelicEffect, Relic> GetOwnedRelicsSnapshot(RelicManager manager)
        {
            var dict = GetOwnedRelics(manager);
            return dict == null
                ? (IReadOnlyDictionary<RelicEffect, Relic>)new Dictionary<RelicEffect, Relic>()
                : new Dictionary<RelicEffect, Relic>(dict);
        }

        
        public static bool TryGetOwnedRelic(RelicManager manager, RelicEffect effect, out Relic? relic)
        {
            relic = null;
            var dict = GetOwnedRelics(manager);
            return dict != null && dict.TryGetValue(effect, out relic);
        }
    }
}