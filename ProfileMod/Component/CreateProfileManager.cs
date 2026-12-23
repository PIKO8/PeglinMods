using System.Collections.Generic;
using System.Linq;
using ProfileMod.UI;
using static ProfileMod.UI.Ui;
using ProfileMod.Systems;
using ProfileMod.Systems.ProfileCreateType;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class CreateProfileManager : MonoBehaviour
{
  private readonly List<string> _indexToProfile = new();
  private readonly Dictionary<string, AbstractProfileCreateType> _profileCreateTypes = new();
  private CanvasManager _canvasManager = null!;
  private string _currentType = null!;

  public void Init(CanvasManager canvasManager)
  {
    _canvasManager = canvasManager;
    Paint((RectTransform)transform, Color.clear, true);
    var panel = Center(transform, "Create", 860, 670);
    Card(panel);
    Local(Label(Box(panel, "Title", 50, 20, 700, 60), Loc("panel.createprofile", "Create profile"), 40, color: Leaf));
    CloseButton(Box(panel, "Close", 790, 32, 32, 32)).onClick.AddListener(Close);
    ActionButton(Box(panel, "Create", 50, 566, 760, 68), Loc("createprofile.button.create", "Create"), true)
      .onClick.AddListener(FinalCreateProfile);

    var dropdown = Fields.Dropdown(Box(panel, "Type", 50, 92, 760, 52));
    foreach (var type in ProfileSystem.ProfileTypes)
    {
      var name = type.ProfileMonoCreateName;
      var form = Box(panel, name, 50, 168, 760, 380);
      form.gameObject.SetActive(false);
      if (type.ProfileMonoCreateType == typeof(SimpleProfileCreateType)) Fields.SimpleForm(form);
      var controller = (AbstractProfileCreateType)form.gameObject.AddComponent(type.ProfileMonoCreateType);
      controller.Init();
      _profileCreateTypes.Add(name, controller);
      _indexToProfile.Add(name);
    }

    _currentType = _indexToProfile[0];
    dropdown.options = _indexToProfile.Select(x => new TMP_Dropdown.OptionData(x)).ToList();
    dropdown.onValueChanged.AddListener(OnTypeChange);
    dropdown.gameObject.SetActive(_indexToProfile.Count > 1);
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