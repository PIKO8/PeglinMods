using JetBrains.Annotations;
using ToolBox.Serialization;

namespace ProfileMod.Api.Files.Type;

public class CustomSaveType
{
  internal CustomSaveType(string name, string file, DataSerializer.SaveType? original = null, [CanBeNull] CustomSaveType backup = null)
  {
    Name = name;
    File = file;
    Original = original;
    Backup = backup;
  }
  public string Name { get; }
  public string File { get; }
  public CustomSaveType Backup { get; }
  public DataSerializer.SaveType? Original { get; }
}