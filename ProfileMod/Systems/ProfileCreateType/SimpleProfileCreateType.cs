using System;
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
  public ToggleEntry CopySave;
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

    CopySave = entries.Get<ToggleEntry>("Copy");
    UnlockAchievements = entries.Get<ToggleEntry>("Achievements");
    
    ErrorText = entries.Get<TextEntry>("Errors")?.Text;
  }

  // public void OnEnable()
  // {
  //   ClearState();
  // }

  public override void ClearState()
  {
    UpdateFreeIndex();
    IdEntry.IsWrite = false;
    // TODO save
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

  private void UpdateFreeIndex()
  {
    int id = _freeDefaultIndex = CreateDefaultUniqueId();
    IdEntry.Input.placeholder.GetComponent<TMP_Text>().text = $"profile_{id}";
    IdEntry.Input.text = $"profile_{id}";
    Name.placeholder.GetComponent<TMP_Text>().text = $"Profile {id}";
    Name.text = $"Profile {id}";
    IdEntry.IsWrite = false;
  }

  public override ProfileCreateHolder CreateProfile()
  {
    ClearErrorsIfNeed();
    var id = IdEntry.Input.text;
    if (ProfileFileSystem.HasProfileDirectory(id))
    {
      if (!IdEntry.IsWrite && id == $"profile_{_freeDefaultIndex}")
      {
        SetWarning($"Profile with id '{id}' already exists. Auto updated.\nAgain press 'Create' to create profile.");
        UpdateFreeIndex();
      }
      else
      {
        SetError($"Profile with id {id} already exists");
      }
      return null;
    }
    if (string.IsNullOrWhiteSpace(id))
    {
      SetError("Profile id can't be empty");
      return null;
    }
    var profileName = Name.text;
    if (string.IsNullOrWhiteSpace(profileName))
    {
      SetError("Profile name can't be empty");
      return null;
    }
    Profile profile = Profile.Create(id, profileName);
    profile.CanUnlockAchievements = UnlockAchievements?.State ?? false;
    
    return new SimpleProfileCreateHolder(profile, CopySave?.State ?? false);
  }
  
  public static int CreateDefaultUniqueId()
  {
    return ProfileFileSystem.GetFirstAvailableNum();
  }
}