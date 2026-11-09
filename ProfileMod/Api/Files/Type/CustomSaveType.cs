using System;
using JetBrains.Annotations;
using Peglin.OdinSerializer;
using ToolBox.Serialization;

namespace ProfileMod.Api.Files.Type;

public class CustomSaveType
{
  internal CustomSaveType(string name, string file, DataSerializer.SaveType? original = null, CustomSaveType? backup = null)
  {
    Name = name;
    File = file;
    Original = original;
    Backup = backup;
  }
  public string Name { get; }
  public string File { get; }
  public CustomSaveType? Backup { get; }
  public DataSerializer.SaveType? Original { get; }
}

public class CustomSaveTypeFormatter : MinimalBaseFormatter<CustomSaveType>
{
  private static readonly Serializer<string> StringSerializer = Serializer.Get<string>();

  protected override void Read(
    ref CustomSaveType value, IDataReader reader)
  {
    string name = StringSerializer.ReadValue(reader);
    value = CustomSaveTypes.Get(name) ?? throw new Exception($"Custom save type {name} not found");
  }

  protected override void Write(ref CustomSaveType value, IDataWriter writer)
  {
    StringSerializer.WriteValue(value.Name, writer);
  }
}