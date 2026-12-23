using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class ModEntryStateController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
  public Graphic? backgroundImage;

  public Color normalColor = UI.Ui.Tile;
  public Color hoverColor = UI.Ui.Hover;
  public Color selectedColor = UI.Ui.Active;

  public event Action? OnTabSelected;

  private bool _isSelected = false;
  private bool _isHovered = false;

  public void SetSelected(bool selected)
  {
    _isSelected = selected;
    UpdateVisuals();
  }

  private void OnDisable()
  {
    _isHovered = false;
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