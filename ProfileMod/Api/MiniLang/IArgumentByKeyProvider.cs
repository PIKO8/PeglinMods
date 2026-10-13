namespace ProfileMod.Api.MiniLang;

public interface IArgumentByKeyProvider
{
  bool TryGetArgument(string key, out object? value);
}