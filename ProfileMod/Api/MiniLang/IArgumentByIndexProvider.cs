namespace ProfileMod.Api.MiniLang;

public interface IArgumentByIndexProvider
{
  bool TryGetArgument(int index, out object? value);
}