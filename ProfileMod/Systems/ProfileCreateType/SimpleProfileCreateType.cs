using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Entry;
using ProfileMod.Utils;
using TMPro;

namespace ProfileMod.Systems.ProfileCreateType;

[SuppressMessage("ReSharper", "InconsistentNaming")]
public class SimpleProfileCreateType : EntriesProfileCreateType
{
  public TMP_InputField Name;
  public OptionalInputEntry IdEntry;
  public ToggleEntry UnlockAchievements;
  public TMP_Text ErrorText;

  
  private bool _isErrors = false;
  private int _freeDefaultIndex = 0;
  
  protected override void EntriesInit(Dictionary<string, AbstractEntry> entries)
  {
    Name = entries.Get<InputEntry>("ProfileNameInput")?.Input;
    if (Name != null) Name.onValueChanged.AddListener(SetValidateIdText);
    
    IdEntry = entries.Get<OptionalInputEntry>("ProfileIdInput");
    if (IdEntry != null) IdEntry.Input.onValidateInput += (text, index, addedChar) =>
    {
      ClearErrorsIfNeed();
      return IdUtils.ValidateIdInput(text, index, addedChar);
    };

    UnlockAchievements = entries.Get<ToggleEntry>("Achievements");
    
    ErrorText = entries.Get<TextEntry>("Errors")?.Text;
  }

  // public void OnEnable()
  // {
  //   ClearState();
  // }

  public override void ClearState()
  {
    int id = _freeDefaultIndex = CreateDefaultUniqueId();
    IdEntry.Input.placeholder.GetComponent<TMP_Text>().text = $"profile_{id}";
    IdEntry.Input.text = $"profile_{id}";
    Name.placeholder.GetComponent<TMP_Text>().text = $"Profile {id}";
    Name.text = $"Profile {id}";
    IdEntry.IsWrite = false;
    UnlockAchievements.State = false;
    ClearErrors();
  }

  public void ClearErrorsIfNeed()
  {
    if (!_isErrors) return;
    ClearErrors();
  }
  
  private void ClearErrors()
  {
    _isErrors = false;
    ErrorText.text = "";
  }

  private void SetErrorsText(string text, string color)
  {
    _isErrors = true;
    ErrorText.text = $"<color=\"{color}\">{text}</color>";
  }
  
  public void SetError(string text) => SetErrorsText(text, "red");
  public void SetWarning(string text) => SetErrorsText(text, "yellow");
  public void SetInfo(string text) => SetErrorsText(text, "white");
  
  public void SetValidateIdText(string text)
  {
    if (IdEntry.IsWrite) return;
    var formated = IdUtils.ValidateIdFromName(text);
    IdEntry.Input.text = string.IsNullOrWhiteSpace(formated) ? $"profile_{_freeDefaultIndex}" : formated;
    ClearErrorsIfNeed();
  }
  
  public override ProfileCreateHolder CreateProfile()
  {
    ClearErrorsIfNeed();
    SetError("Not implemented");
    return null;
  }
  
  public static int CreateDefaultUniqueId()
  {
    return 1; // TODO use scan folder all Profiles
  }
}