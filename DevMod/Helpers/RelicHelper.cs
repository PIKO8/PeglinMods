using System.IO;
using System.Text;
using I2.Loc;
using Relics;

namespace DevMod.Helpers;

public static class RelicHelper
{

  public static void ExtractAllRelicLocalizations(RelicSet globalRelics)
  {
    var currentLanguage = LocalizationManager.CurrentLanguage;
    var file = Path.Combine(DevMod.ExtractFolder, "Relic", $"localizations{(currentLanguage != null ? "_" + currentLanguage : "")}.txt");

    var sb = new StringBuilder();
    
    foreach (var relic in globalRelics.relics)
    {
      sb.AppendLine(relic.locKey);
      
      if (LocalizationManager.TryGetTranslation(relic.nameKey, out var name))
        sb.AppendLine("name: " + name);
      else 
        sb.AppendLine("name: " + relic.nameKey);
      
      if (LocalizationManager.TryGetTranslation(relic.descKey, out var desc)) 
        sb.AppendLine("desc: " + desc);
      else 
        sb.AppendLine("desc: " + relic.descKey);
      sb.AppendLine();
    }

    if (Path.GetDirectoryName(file) is { } dirName && !Directory.Exists(dirName)) Directory.CreateDirectory(dirName);
    if (File.Exists(file)) File.Delete(file);
    File.WriteAllText(file, sb.ToString(), Encoding.UTF8);
  }
  
}