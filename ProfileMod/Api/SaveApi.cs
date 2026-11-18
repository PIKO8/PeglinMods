using System;
using System.Collections.Generic;
using ProfileMod.Api.Files;
using ProfileMod.Api.Files.Type;

namespace ProfileMod.Api;

public static class SaveApi
{
  private static readonly Dictionary<CustomSaveType, IDataSerializer> Serializers = new();

  public static event Action? OnInit;
  public static ICustomFileSystemInterface? CustomFileSystem { get; private set; }

  public static IDataSerializer? GetSerializer(CustomSaveType type)
  {
    if (CustomFileSystem == null) return null;
    if (Serializers.TryGetValue(type, out var cached)) return cached;
    IDataSerializer serializer = type.Original.HasValue
      ? new OriginalDataSerializer(type)
      : new CustomDataSerializer(type, CustomFileSystem);
    Serializers.Add(type, serializer);
    return serializer;
  }
  
  internal static void Init(ICustomFileSystemInterface customFileSystem)
  {
    CustomFileSystem = customFileSystem;
    OnInit?.Invoke();
  }
}