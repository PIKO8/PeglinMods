using System;
using System.IO;
using UnityEngine;

namespace ProfileMod.Utils;

public interface IRefResource<out T> : IDisposable where T : UnityEngine.Object
{
  T? Asset { get; }
  public IRefGuardedResource<T> Guarded() => new RefGuardedResource<T>(this);
  T Acquire();
  void Release();
}

public interface IRefGuardedResource<out T> : IDisposable where T : UnityEngine.Object
{
  T Asset { get; }
}

public struct RefGuardedResource<T> : IRefGuardedResource<T> where T : UnityEngine.Object
{
  private IRefResource<T>? _resource;
  public T Asset => _resource == null 
    ? throw new ObjectDisposedException(nameof(RefGuardedResource<T>)) 
    : _resource.Asset ?? throw new InvalidOperationException("Resource is not loaded");
  public RefGuardedResource(IRefResource<T> resource)
  {
    _resource = resource;
    resource.Acquire();
  }
  public void Dispose()
  {
    _resource?.Release();
    _resource = null;
  }
}

public class RefCountedResource<T>(Func<T> factory, Action? onRelease = null) : IRefResource<T>
  where T : UnityEngine.Object
{
  // Factory function that handles resource loading
  private readonly Func<T> _factory =
    factory ?? throw new ArgumentNullException(nameof(factory));

  private int _refCount;
  private readonly object _lock = new object();

  // Property for safe access to the resource
  public T? Asset { get; private set; }
  
  // Acquire the resource (increment reference count)
  public T Acquire()
  {
    lock (_lock)
    {
      if (_refCount == 0 && Asset == null)
      {
        Asset = _factory(); // Load the resource only on the first request
        
        // Validate the resource
        if (Asset == null)
          throw new InvalidOperationException("Factory returned null");
      }

      _refCount++;
      return Asset ?? throw new InvalidOperationException("Resource is not loaded");
    }
  }

  // Release the resource (decrement reference count)
  public void Release()
  {
    Action? releaseAction = null;
    T? localAsset = null;

    lock (_lock)
    {
      if (_refCount <= 0) return;

      _refCount--;

      if (_refCount == 0 && Asset != null)
      {
        // Save reference to a local variable before clearing
        localAsset = Asset;
        Asset = default;
        releaseAction = onRelease;
      }
    }

    if (localAsset != null)
    {
      // Destroy the Unity object to free memory
      UnityEngine.Object.Destroy(localAsset);
    }

    // Execute additional cleanup (e.g., releasing linked resources)
    releaseAction?.Invoke();
  }
  
  public void Dispose()
  {
    lock (_lock)
    {
      while (_refCount > 0)
        Release();
    }
  }
}

public class RefStaticResource<T>(T asset) : IRefResource<T>
  where T : UnityEngine.Object
{

  public T Asset => asset;

  public T Acquire()
  {
    return asset;
  }

  public void Release()
  {
    // Nope
  }
  
  public void Dispose()
  {
    // Nope
  }
}

public static class RefCountedResource
{
  // Utility flag to quickly check if an image file exists before creating a resource container
  public static bool FileExists(string? filePath) =>
    !string.IsNullOrEmpty(filePath) && File.Exists(filePath);

  // Creates a reference-counted container for Texture2D from a file path
  public static RefCountedResource<Texture2D> LoadTexture2D(string filePath)
  {
    if (string.IsNullOrEmpty(filePath))
      throw new ArgumentException("File path cannot be null or empty", nameof(filePath));

    return new RefCountedResource<Texture2D>(() =>
    {
      if (!File.Exists(filePath))
        throw new FileNotFoundException($"Texture file not found at: {filePath}");

      byte[] fileData = File.ReadAllBytes(filePath);
      Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

      if (texture.LoadImage(fileData))
      {
        return texture;
      }

      UnityEngine.Object.Destroy(texture);
      throw new InvalidOperationException($"Failed to convert file data into Texture2D from: {filePath}");
    });
  }

  public static (RefCountedResource<Texture2D> texture, RefCountedResource<Sprite> sprite) 
    LoadSprite(string filePath, float pixelsPerUnit = 100.0f)
  {
    RefCountedResource<Texture2D> textureResource = LoadTexture2D(filePath);
    return (textureResource, LoadSprite(textureResource, pixelsPerUnit));
  }
  
  // Creates a reference-counted container for Sprite, safely linked to its texture lifetime
  public static RefCountedResource<Sprite> LoadSprite(IRefResource<Texture2D> textureResource, float pixelsPerUnit = 100.0f)
  {
    // Return a sprite tightly bound to the lifetime of its underlying texture
    return new RefCountedResource<Sprite>(Factory, OnRelease);

    // 1. Factory function for the Sprite
    Sprite Factory()
    {
      bool acquired = false;
      try
      {
        // Increment the texture ref count since the sprite starts using it
        var texture = textureResource.Acquire();
        acquired = true;

        Rect rect = new Rect(0, 0, texture.width, texture.height);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        var sprite = Sprite.Create(texture, rect, pivot, pixelsPerUnit);

        if (sprite == null)
          throw new InvalidOperationException("Failed to create Sprite.");

        return sprite;
      }
      catch
      {
        if (acquired)
          textureResource.Release();
        throw;
      }
    }

    // 2. Cleanup callback: decrement texture ref count when the sprite is destroyed
    void OnRelease()
    {
      textureResource.Release();
    }
  }
  
  public static RefCountedResource<T> Load<T>(Func<T> factory) where T : UnityEngine.Object => new(factory);
  public static RefStaticResource<T> Static<T>(T asset) where T : UnityEngine.Object => new(asset);
  
  
  public static RefCountedResource<T> 
    LoadAsset<T>(this IRefResource<AssetBundle> bundleResource, string assetName) 
    where T : UnityEngine.Object
  {
    return new RefCountedResource<T>(Factory, OnRelease);

    T Factory()
    {
      bool acquired = false;
      try
      {
        // Load the asset from the bundle
        var bundle = bundleResource.Acquire();
        acquired = true;

        var asset = bundle.LoadAsset<T>(assetName);
        if (asset == null)
          throw new InvalidOperationException($"Asset {assetName} not found in bundle.");

        return asset;
      }
      catch
      {
        // Release the bundle resource if an exception occurs
        if (acquired) bundleResource.Release();
        throw;
      }
    }

    void OnRelease()
    {
      bundleResource.Release();
    }
  }

}