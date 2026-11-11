using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace ProfileMod.Utils;

[RequireComponent(typeof(Image))]
public class RefImage : MonoBehaviour
{
  public Image Image { get; private set; } = null!;
  private IRefResource<Sprite>? _resource;
  private Sprite? _acquiredSprite;

  public event System.Action<RefImage>? OnAcquire;
  public event System.Action<RefImage>? OnRelease;
  
  private void Awake()
  {
    Image = GetComponent<Image>();
  }

  /// <summary>
  /// Sets a new sprite resource. The previous resource is automatically released.
  /// </summary>
  public void SetResource(IRefResource<Sprite>? newResource)
  {
    if (_resource == newResource) return;

    // Release the old sprite if it was active
    try
    {
      ReleaseCurrent();
    }
    finally
    {

      _resource = newResource;

      // If the component is active, acquire the new resource immediately
      if (isActiveAndEnabled)
      {
        AcquireCurrent();
      }
    }
  }

  private void OnEnable()
  {
    AcquireCurrent();
  }

  private void OnDisable()
  {
    ReleaseCurrent();
  }

  private void OnDestroy()
  {
    try
    {
      ReleaseCurrent();
    }
    finally
    {
      _resource = null; // Clear the resource reference
      OnRelease = null;
      OnAcquire = null;
    }
  }

  private void AcquireCurrent()
  {
    if (_resource == null || _acquiredSprite != null) return;
    
    try
    {
      _acquiredSprite = _resource.Acquire();
      Image.sprite = _acquiredSprite;
      OnAcquire?.Invoke(this);
    }
    catch (System.Exception ex)
    {
      Debug.LogError($"[RefImage] Failed to acquire sprite: {ex.Message}", this);
      ReleaseCurrent();
    }
  }

  private void ReleaseCurrent()
  {
    if (_resource == null || _acquiredSprite == null) return;

    try
    {
      OnRelease?.Invoke(this);
    }
    finally
    {
      if (Image != null) Image.sprite = null;
      _acquiredSprite = null; 
      _resource.Release();
    }
  }
}