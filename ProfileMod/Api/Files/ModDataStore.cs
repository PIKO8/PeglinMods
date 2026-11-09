namespace ProfileMod.Api.Files;

public class ModDataStore(IDataSerializer serializer, string prefix)
{
  private string GetKey(string key)
  {
    return string.IsNullOrEmpty(prefix) ? key : $"{prefix}:{key}";
  }

  public void Save<T>(string key, T value, bool saveFile = true)
  {
    serializer.SaveModData(GetKey(key), value, saveFile);
  }

  public T? Load<T>(string key)
  {
    return serializer.LoadModData<T>(GetKey(key));
  }

  public bool TryLoad<T>(string key, out T? value)
  {
    return serializer.TryLoadModData(GetKey(key), out value);
  }

  public bool Has(string key)
  {
    return serializer.Has(GetKey(key));
  }

  public bool Delete(string key, bool saveFile = true)
  {
    return serializer.DeleteModData(GetKey(key), saveFile);
  }
}