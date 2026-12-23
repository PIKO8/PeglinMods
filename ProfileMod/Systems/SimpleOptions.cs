using System.IO;
using Newtonsoft.Json.Linq;
using ProfileMod.Api.MiniLang;
using UnityEngine;

namespace ProfileMod.Systems;

public class SimpleOptions
{
  public static readonly SimpleOptions Instance = new();
  private SimpleOptions() {}

  private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "profilemod.json");

  public string? LastProfileId { get; set; }
  public string? Lang { get; set; }


  public void Load()
  {
    if (!File.Exists(SavePath)) return;
    var json = File.ReadAllText(SavePath);
    var obj = JObject.Parse(json);
    LastProfileId = obj["lastProfileId"]?.Value<string>();
    Lang = obj["lang"]?.ToString();
    MiniLocalization.CurrentLanguage = Lang ?? "en";
  }

  public void Save()
  {
    var obj = new JObject { ["lang"] = Lang, ["lastProfileId"] = LastProfileId };
    if (!Directory.Exists(Path.GetDirectoryName(SavePath))) Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);
    if (File.Exists(SavePath)) File.Delete(SavePath);
    File.WriteAllText(SavePath, obj.ToString());
  }
  
}