using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ModEntryStateController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
  public Image? backgroundImage;
    
  public Color normalColor = new Color(0.1937f, 0.298f, 0.2595f, 1f);
  public Color hoverColor = new Color(0.25f, 0.38f, 0.33f, 1f);
  public Color selectedColor = new Color(0.35f, 0.52f, 0.45f, 1f);

  public event Action? OnTabSelected;

  private bool _isSelected = false;
  private bool _isHovered = false;

  public void SetSelected(bool selected)
  {
    _isSelected = selected;
    UpdateVisuals();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    _isHovered = true;
    UpdateVisuals();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    _isHovered = false;
    UpdateVisuals();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    _isSelected = true;
    UpdateVisuals();
    OnTabSelected?.Invoke();
  }

  private void UpdateVisuals()
  {
    if (backgroundImage is null) return;
    if (_isSelected)
    {
      backgroundImage.color = selectedColor;
    }
    else if (_isHovered)
    {
      backgroundImage.color = hoverColor;
    }
    else
    {
      backgroundImage.color = normalColor;
    }
  }
}