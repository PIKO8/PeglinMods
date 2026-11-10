using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BepInEx.Logging;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.MiniLang;
using ProfileMod.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ModsListManager : MonoBehaviour
{
  
  private CanvasManager _canvasManager = null!;
  private Transform? _content;

  private static readonly ManualLogSource Logger = ProfileModPlugin.Logger;
  
  private ModEntry? _selectedEntry;
  private LeftManager? _leftManager;

  private event Action? OnDisableEvent;
  private void OnDisable() => OnDisableEvent?.Invoke();
  
  internal void Init(CanvasManager canvasManager)
  {
    _canvasManager = canvasManager;
    
    var background = transform.Find("Background");
    if (background is not null) 
    {
      var img = background.gameObject.AddComponent<ProceduralImage>();
      img.color = new Color(0, 0, 0, 0.25f);
      img.borderWidth = 0;
    }

    transform.Find("Close")
      ?.GetComponent<Button>()
      ?.onClick.AddListener(Close);

    var viewport = transform.Find("Rigth/Scroll View/Viewport");
    
    viewport?.gameObject.GetComponent<Button>().onClick.AddListener(() => ClickModEntry(null));
    _content = viewport?.Find("Content");

    if (_content is null)
    {
      Logger.LogError("Content (ModList) not found");
      return;
    }
    
    var refPrefab = ProfileModPlugin.Instance.Bundle.LoadAsset<GameObject>("Assets/ProfileMod/Prefabs/ModEntry.prefab");
    var isClean = false;

    void CleanPrefab()
    {
      if (isClean) return;
      refPrefab.Dispose();
      isClean = true;
    }
    OnDisableEvent += CleanPrefab;
    var prefab = refPrefab.Acquire();

    foreach (var info in ModsApi.Instance.Mods)
    {
      var obj = Instantiate(prefab, _content);
      obj.name = "ModEntry (" + info.Name + ")";
      var modEntry = obj.AddComponent<ModEntry>();
      modEntry.Init(info);
      modEntry.OnClick += ClickModEntry;
      obj.SetActive(true);
    }
    
    
    var left = transform.Find("Left");
    left?.gameObject.SetActive(false);
    
    _leftManager = left?.gameObject.AddComponent<LeftManager>();
    _leftManager?.Init();
    
  }

  private class LeftManager : MonoBehaviour
  {
    
    private Image _image = null!;
    private MiniLocalizedText _text = null!;
    private MiniLocalizedText _description = null!;
    private readonly Dictionary<string, IRefResource<Sprite>> _sprites = new();


    private void OnDestroy()
    {
      _image.sprite = null;
      foreach (var (_, refResource) in _sprites)
      {
        refResource.Release();
      }
      _sprites.Clear();
    }

    public void Init()
    {
      var imageObj = transform.Find("ColumnTop/ImageContainer/Image");
      if (imageObj is null) Logger.LogError("[LeftManager] Image not found");
      else _image = imageObj.GetComponent<Image>();
      var textObj = transform.Find("ColumnTop/TextContainer/Text");
      if (textObj is null) Logger.LogError("[LeftManager] Text not found");
      else _text = MiniLocalizedText.AddToGameObject(textObj.gameObject)!;
      var descriptionObj = transform.Find("ColumnCenter/Description");
      if (descriptionObj is null) Logger.LogError("[LeftManager] Description not found");
      // else _description = transform.Find("ColumnCenter/Description").GetComponent<TextMeshProUGUI>();
      else _description = MiniLocalizedText.AddToGameObject(descriptionObj.gameObject)!;
    }

    public void Active(ModEntry entry)
    {
      var info = entry.Info;
      if (info.Icon is not null)
      {
        if (_sprites.TryGetValue(info.Id, out var refResource))
        {
          _image.sprite = refResource.Asset;
        }
        else
        {
          Sprite? icon = null;
          try
          {
            icon = info.Icon.Acquire();
            _sprites.Add(info.Id, info.Icon);
            _image.sprite = icon;
          }
          catch (Exception e)
          {
            Debug.LogException(e);
            _image.sprite = null;
            _image.color = _image.color with { a = 0.1f };
            if (icon is not null) info.Icon.Release();
            _sprites.Remove(info.Id);
          }
        }
      }
      else
      {
        _image.color = _image.color with { a = 0.1f };
      }
      _text.Template = entry.CreateText();
      _description.Template = entry.Info.Description;
      gameObject.SetActive(true);
    }

    public void Deactivate()
    {
      _image.sprite = null;
      _image.color = _image.color with { a = 1f };
      gameObject.SetActive(false);
    }
  }
  
  private void ClickModEntry(ModEntry? entry)
  {
    if (_selectedEntry == entry) return;
    var old = _selectedEntry;
    DeselectModEntry(old);
    _selectedEntry = entry; 
    SelectModEntry(entry);
  }

  private void DeselectModEntry(ModEntry? entry)
  {
    entry?.Deselect();
    _leftManager?.Deactivate();
  }
  private void SelectModEntry(ModEntry? entry)
  {
    if (entry != null) _leftManager?.Active(entry);
  }
  
  private void NonWindowClick()
  {
    if (_selectedEntry != null) ClickModEntry(null);
    else Close();
  }

  private void OnDestroy()
  {
    if (gameObject.activeSelf) Close();
    else if (_canvasManager.NonWindowClickManager != null) 
      _canvasManager.NonWindowClickManager.OnClick -= NonWindowClick;
  }
  private void Close()
  {
    if (_canvasManager.NonWindowClickManager != null) 
      _canvasManager.NonWindowClickManager.OnClick -= NonWindowClick;
    _canvasManager.BaseState(true);
    this.gameObject.SetActive(false);
  }

  public void Open()
  {
    if (_canvasManager.NonWindowClickManager != null) 
      _canvasManager.NonWindowClickManager.OnClick += NonWindowClick;
    this.gameObject.SetActive(true);
  }
  
}