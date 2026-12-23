using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ProfileMod.Api.MiniLang;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Entry;
using ProfileMod.Systems.SaveProfile;
using ProfileMod.Utils;
using TMPro;

namespace ProfileMod.Systems.ProfileCreateType;

[SuppressMessage("ReSharper", "InconsistentNaming")]
public class SimpleProfileCreateType : EntriesProfileCreateType
{
  public TMP_InputField? Name;
  public OptionalInputEntry? IdEntry;
  public ToggleEntry? CopySave;
  public ToggleEntry? UnlockAchievements;
  public MiniLocalizedText? ErrorText;
  
  private bool _isErrors = false;
  private int _freeDefaultIndex = 0;
  
  protected override void EntriesInit(Dictionary<string, AbstractEntry> entries)
  {
    Name = entries.Get<InputEntry>("ProfileNameInput")?.Input;
    Name?.onValueChanged.AddListener(SetValidateIdText);

    IdEntry = entries.Get<OptionalInputEntry>("ProfileIdInput");
    IdEntry?.Toggle.onValueChanged.AddListener(manual =>
    {
      if (!manual && Name != null) SetValidateIdText(Name.text);
    });
    if (IdEntry is not null) IdEntry.Input.onValidateInput += (text, index, addedChar) =>
    {
      ClearErrorsIfNeed();
      return IdUtils.ValidateIdInput(text, index, addedChar);
    };

    CopySave = entries.Get<ToggleEntry>("Copy");
    UnlockAchievements = entries.Get<ToggleEntry>("Achievements");
    UnlockAchievements?.gameObject.SetActive(false); // Disable in Beta. TODO: Make balance system
    
    ErrorText = entries.Get<TextEntry>("Errors")?.Text;
    ErrorText?.SetArguments();
  }

  public override void ClearState()
  {
    UpdateFreeIndex();
    if (IdEntry is not null) IdEntry.IsWrite = false;
    // TODO save
    if (UnlockAchievements is not null) UnlockAchievements.State = false;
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
    if (ErrorText is not null) ErrorText.Template = "";
  }

  private void SetErrorsText(string? loc, string text, string color)
  {
    _isErrors = true;
    if (ErrorText is null) return;
    ErrorText.SetArguments(IdEntry?.Input.text);
    if (loc is null)
    {
      ErrorText.Template = $"<color=\"{color}\">{text}</color>";
    } else
    {
      ErrorText.Template = $"<color=\"{color}\">{MiniLocalizedText.BuildPlaceholder(loc, text)}</color>";
    }
  }
  
  public void SetError(string text, string? loc = null) => SetErrorsText(loc, text, "red");
  public void SetWarning(string text, string? loc = null) => SetErrorsText(loc, text, "yellow");
  public void SetInfo(string text, string? loc = null) => SetErrorsText(loc, text, "white");
  
  public void SetValidateIdText(string text)
  {
    if (IdEntry is null || IdEntry.IsWrite) return;
    var formated = IdUtils.ValidateIdFromName(text);
    IdEntry.Input.text = string.IsNullOrWhiteSpace(formated) ? $"profile_{_freeDefaultIndex}" : formated;
    ClearErrorsIfNeed();
  }

  private void UpdateFreeIndex()
  {
    int id = _freeDefaultIndex = CreateDefaultUniqueId();
    if (IdEntry is not null)
    {
      IdEntry.Input.placeholder.GetComponent<TMP_Text>().text = $"profile_{id}";
      IdEntry.IsWrite = false;
      IdEntry.Input.text = $"profile_{id}";
    }
    if (Name is not null)
    {
      Name.placeholder.GetComponent<TMP_Text>().text = $"Profile {id}";
      Name.text = $"Profile {id}";
    }
  }

  public override ProfileCreateHolder? CreateProfile()
  {
    ClearErrorsIfNeed();
    var id = IdEntry?.Input.text;
    if (id != null && ProfileFileSystem.HasProfileDirectory(id))
    {
      if (!IdEntry!.IsWrite && 
          /* id == $"profile_{_freeDefaultIndex}"*/ 
          id.StartsWith("profile_") && 
          int.TryParse(id["profile_".Length..], out var num) && num > 0)
      {
        SetWarning($"Profile with id '{id}' already exists. Auto updated.\nAgain press 'Create' to create profile.", "profilemod.createprofile.simple.warn.id_exists");
        UpdateFreeIndex();
      }
      else
      {
        SetError($"Profile with id {id} already exists", "profilemod.createprofile.simple.error.id_exists");
      }
      return null;
    }
    if (string.IsNullOrWhiteSpace(id))
    {
      SetError("Profile id can't be empty", "profilemod.createprofile.simple.error.id_empty");
      return null;
    }
    var profileName = Name?.text;
    if (string.IsNullOrWhiteSpace(profileName))
    {
      SetError("Profile name can't be empty", "profilemod.createprofile.simple.error.name_empty");
      return null;
    }
    Profile profile = Profile.Create(id, profileName, SimpleSaveProfile.Key.ToString());
    profile.CanUnlockAchievements = UnlockAchievements?.State ?? false;
    
    return new SimpleProfileCreateHolder(profile, CopySave?.State ?? false);
  }
  
  public static int CreateDefaultUniqueId()
  {
    return ProfileFileSystem.GetFirstAvailableNum();
  }
}