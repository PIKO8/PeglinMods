using System;
using System.Collections.Generic;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;

namespace ProfileMod.Api;

public class SaveApi
{
  public static SaveApi Instance { get; } = new SaveApi();
  private SaveApi() {}

  public event Action? OnInit;
  public ICustomFileSystemInterface? CustomFileSystem { get; private set; } = null;

  private readonly Dictionary<CustomSaveType, IDataSerializer> _serializers = new();

  public IDataSerializer? GetSerializer(CustomSaveType type)
  {
    if (CustomFileSystem == null) return null;
    if (_serializers.TryGetValue(type, out var serializer0)) return serializer0;
    IDataSerializer serializer = type.Original.HasValue
        ? new OriginalDataSerializer(type)
        : new CustomDataSerializer(type, CustomFileSystem)
        ;
    _serializers.Add(type, serializer);
    return serializer;
  }
  
  internal void Init(ICustomFileSystemInterface customFileSystem)
  {
    CustomFileSystem = customFileSystem;
    OnInit?.Invoke();
  }
}