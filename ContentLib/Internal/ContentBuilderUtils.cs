using ContentLib.Api;
using System.Collections.Generic;

namespace ContentLib.Internal;

internal static class ContentBuilderUtils
{
  public static void Localize(Registration.View view, string prefix, string key, Lang lang, string value)
  {
    var finalKey = view.LocalizationKey(prefix, key);
    var l = view.Registries.Localization;
    var old = l.Get(finalKey);
    if (old == null)
    {
      l.Add(finalKey, new Dictionary<Lang, string> { [lang] = value });
      return;
    }
    if (old.TryAdd(lang, value)) return;
    ContentLib.Logger.LogWarning($"Localization key {finalKey} already exists");
  }
}