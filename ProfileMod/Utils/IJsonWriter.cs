using Newtonsoft.Json.Linq;

namespace ProfileMod.Utils;

public interface IJsonWriter<out TImpl>
{
  public void WriteTo(JObject jo);
  // public static abstract TImpl? ReadFrom(JObject jo);
}