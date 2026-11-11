using System;
using System.Collections.Generic;
using System.Linq;
using ProfileMod.Api.MiniLang;
using ProfileMod.Systems;
using ProfileMod.Systems.ProfileCreateType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class CreateProfileManager : MonoBehaviour
{
  private List<string> _indexToProfile;
  private Dictionary<string, AbstractProfileCreateType> _profileCreateTypes;
  
  private CanvasManager _canvasManager;
  private Button _finalCreate;
  private TMP_Dropdown _profileType;
  private string _currentType;
  public void Init(CanvasManager canvasManager)
  {
    _canvasManager = canvasManager;
    
    var background = transform.Find("Background");
    if (background is null)
    {
      ProfileModPlugin.Logger.LogError("Can't find background");
      return;
    }

    {
      var img = background.gameObject.AddComponent<ProceduralImage>();
      img.color = new Color(0, 0, 0, 0.25f);
      img.borderWidth = 0;
    }
    
    background.Find("Close")
      ?.GetComponent<Button>()
      ?.onClick.AddListener(Close);
    
    _finalCreate = background.Find("Create")?.GetComponent<Button>();
    MiniLocalizedText.AddToButton(_finalCreate);
    _finalCreate?.onClick.AddListener(FinalCreateProfile);

    var profileTypes =
      ProfileSystem.ProfileTypes.ToDictionary(
        x => x.ProfileMonoCreateName, 
        x => x.ProfileMonoCreateType
      );
    _indexToProfile = profileTypes.Keys.ToList();
    _profileCreateTypes = new Dictionary<string, AbstractProfileCreateType>();
    
    _profileType = background.Find("Type")?.GetComponent<TMP_Dropdown>();
    if (_profileType != null)
    {
      _profileType.onValueChanged.AddListener(OnTypeChange);
      _profileType.options = _indexToProfile.Select(x => new TMP_Dropdown.OptionData(x)).ToList();
      _currentType = _indexToProfile[0];
    }

    if (_indexToProfile.Count == 1)
    {
      _profileType?.gameObject.SetActive(false); // Disable dropdown
    }
    
    var content = background.Find("Content");
    foreach (Transform t in content)
    {
      var obj = t.gameObject;
      var typeName = obj.name;
      var type = profileTypes.GetValueOrDefault(typeName, null);
      if (type != null)
      {
        AbstractProfileCreateType createType;
        if (TryGetComponent(type, out var component))
        {
          createType = component as AbstractProfileCreateType;
        }
        else
        {
          createType = obj.AddComponent(type) as AbstractProfileCreateType;
        }
        if (createType is null)
        {
          ProfileModPlugin.Logger.LogError($"Can't add or find component {typeName}");
          continue;
        }
        createType.Init();
        _profileCreateTypes[typeName] = createType;
      }
    }
    
  }

  private void OnTypeChange(int index)
  {
    var typeName = _indexToProfile[index];
    if (typeName == _currentType) return;
    var old = _currentType;
    _currentType = typeName;
    var oldObj = _profileCreateTypes[old];
    oldObj.gameObject.SetActive(false);
    var newObj = _profileCreateTypes[typeName];
    newObj.gameObject.SetActive(true);
    newObj.ClearState();
  }
  
  public void Close()
  {
    _canvasManager.BaseState(true);
    this.gameObject.SetActive(false);
  }

  public AbstractProfileCreateType GetCurrentType() => _profileCreateTypes[_currentType];
  
  public void FinalCreateProfile()
  {
    var profile = GetCurrentType().CreateProfile();
    if (profile == null) return;
    ProfileSystem.NewProfile(profile);
    Close();
  }

  public void StartCreateProfile()
  {
    var current = GetCurrentType();
    current.ClearState();
    current.gameObject.SetActive(true);
    this.gameObject.SetActive(true);
  }
  
}