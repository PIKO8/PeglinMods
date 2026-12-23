using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Logging;
using ProfileMod.Api;
using ProfileMod.Api.Info;
using ProfileMod.Api.MiniLang;
using ProfileMod.Api.Profile;
using ProfileMod.Component.Modal;
using ProfileMod.Data;
using ProfileMod.Internal;
using ProfileMod.Systems;
using ProfileMod.Systems.Backup;
using ProfileMod.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProfileMod.Component;

public class CanvasManager : MonoBehaviour
{
  private static readonly ManualLogSource Logger = ProfileModPlugin.Logger;
  public static CanvasManager Instance { get; private set; } = null!;
  public NonWindowClickManager NonWindowClickManager { get; private set; } = null!;
  public ModalManager ModalManager { get; private set; } = null!;
  private ProfileScreen _screen = null!;

  private void Awake()
  {
    Instance = this;
    var pages = Ui.Fill(transform, "Pages");
    var group = pages.gameObject.AddComponent<CanvasGroup>();
    var background = Ui.Fill(pages, "NonWindow");
    background.gameObject.AddComponent<MenuBackground>();
    background.gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
    NonWindowClickManager = background.gameObject.AddComponent<NonWindowClickManager>();
    _screen = new ProfileScreen(pages);
    var create = Ui.Fill(pages, "CreateProfileModal").gameObject.AddComponent<CreateProfileManager>();
    create.gameObject.SetActive(false);
    create.Init(this);
    _screen.Create.onClick.AddListener(() =>
    {
      create.StartCreateProfile();
      BaseState(false);
    });

    var mods = Ui.Fill(pages, "ModsListModal").gameObject.AddComponent<ModsListManager>();
    mods.gameObject.SetActive(false);
    mods.Init(this);
    _screen.Mods.onClick.AddListener(() =>
    {
      mods.Open();
      BaseState(false);
    });
    ModalManager = Dialogs.Build(transform, group);
    _screen.Play.onClick.AddListener(() =>
    {
      if (_screen.Selected.IsVanilla) VanillaPlayButtonClicked(_screen.Selected);
      else PlayButtonClicked(_screen.Selected);
    });

    var vanilla = _screen.Add(Profile.GetOrCreateVanilla(Ui.SpriteResource("Vanilla")));
    ProfileEntry? preferred = null;
    foreach (var profile in ProfileModApi.Profiles.Values)
    {
      var entry = _screen.Add(profile);
      if (preferred == null || profile.Id == SimpleOptions.Instance.LastProfileId) preferred = entry;
    }
    _screen.Select(preferred ?? vanilla);
    StartCoroutine(RevealSelection());
    SelectLanguage();
    Logger.LogInfo("Profile selection initialized.");
  }

  public void BaseState(bool state) => _screen.Root.gameObject.SetActive(state);

  internal void CreateProfileEntry(IReadOnlyProfile profile)
  {
    _screen.Select(_screen.Add(profile));
    StartCoroutine(RevealSelection());
  }

  private System.Collections.IEnumerator RevealSelection()
  {
    yield return null;
    var list = _screen.Profiles;
    Canvas.ForceUpdateCanvases();
    var range = list.content.rect.height - list.viewport.rect.height;
    if (range <= 0) yield break;
    foreach (Transform child in list.content)
    {
      if (child.GetComponent<ProfileEntry>().Profile != _screen.Selected) continue;
      list.StopMovement();
      list.verticalNormalizedPosition = 1 - Mathf.Clamp01(-((RectTransform)child).anchoredPosition.y / range);
      break;
    }
  }

  public void SelectLanguage(bool force = false)
  {
    if (!force && SimpleOptions.Instance.Lang != null)
      return;

    var codes = MiniLocalization.Languages.ToArray();

    if (codes.Length == 0)
      return;

    var labels = codes
      .Select(code => MiniLocalization.TryGetTranslation(code, "lang", out var label) ? label : code)
      .ToArray();

    var savedLang = SimpleOptions.Instance.Lang ?? MiniLocalization.DefaultLanguage;

    var selected = FindIndexIgnoreCase(codes, savedLang);

    if (selected < 0)
      selected = FindIndexIgnoreCase(labels, savedLang);

    if (selected < 0)
      selected = FindIndexIgnoreCase(codes, MiniLocalization.DefaultLanguage);

    if (selected < 0)
      selected = 0;

    ModalManager
      .BuilderDropdown()
      .SetSize(620, 310)
      .Heading("Select a language", "profilemod.panel.language")
      .Options(labels)
      .OnDropdown(i =>
      {
        selected = i;
        MiniLocalization.SetLanguage(codes[i]);
      })
      .Value(selected)
      .OnOk(() =>
      {
        var code = codes[selected];

        MiniLocalization.SetLanguage(code);

        SimpleOptions.Instance.Lang = code;
        SimpleOptions.Instance.Save();

        ModalManager.Hide();
      })
      .Show();
  }

  private static int FindIndexIgnoreCase(string[] values, string? search)
  {
    if (string.IsNullOrEmpty(search))
      return -1;

    return Array.FindIndex(values, x => string.Equals(x, search, StringComparison.OrdinalIgnoreCase));
  }

  private void VanillaPlayButtonClicked(IReadOnlyProfile profile)
  {
    if (ProfileModApi.IsBeta)
    {
      ModalManager
        .BuilderDone()
        .Localized("profilemod.vanillaplaybutton.beta")
        .OnDone(() => ModalManager.Hide())
        .Show();
    }
    else if (ModCatalog.GlobalContent.Has(ModTag.Content))
    {
      ModalManager
        .BuilderChoice()
        .Localized("profilemod.vanillaplaybutton.content")
        .OnCancel(() => ModalManager.Hide())
        .OnConfirm(() => PlayButtonClicked(profile))
        .Configure(v => v.SetConfirmLabel("Confirm"))
        .Show();
    }
    else
    {
      PlayButtonClicked(profile);
    }
  }

  private const int MaxChangesToShow = 10;

  private void PlayButtonClicked(IReadOnlyProfile profile)
  {
    var previousModList = profile.DirectoryPath is { } path ? ProfileFileSystem.LoadPreviousModsListFromProfile(path) : null;

    if (previousModList != null)
    {
      var currentModList = ProfileFileSystem.GenerateModsList();
      var changes = currentModList.DiffFrom(previousModList);

      if (changes.Count > 0)
      {
        ShowModChangesDialog(profile, changes);
        return;
      }
    }

    LoadProfile(profile);
  }

  private void ShowModChangesDialog(IReadOnlyProfile profile, IReadOnlyList<ModChange> changes)
  {
    var shown = changes.Take(MaxChangesToShow).Select(FormatModChange).ToList();

    if (changes.Count > MaxChangesToShow)
    {
      var more = MiniLocalization.Resolve("profilemod.modschanged.more", "and {0} more", changes.Count - MaxChangesToShow);
      shown.Add($"<color=#A7CADB>{more}</color>");
    }

    var message = string.Join("\n", shown);

    Logger.LogInfo($"Mods changed for profile '{profile.Name}':\n" +
                   string.Join("\n", changes.Select(FormatModChangePlain)));

    ModalManager
      .BuilderChoice()
      .SetSize(920, 660)
      .Heading(MiniLocalizedText.BuildPlaceholder(
        "profilemod.modschanged.heading", "Mods have changed"))
      .Message(message)
      .OnCancel(() => ModalManager.Hide())
      .OnConfirm(() =>
      {
        ModalManager.Hide();
        LoadProfile(profile);
      })
      .Configure(v => v.SetConfirmLabel(
        MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.confirm", "Continue")))
      .Show();
  }

  private static string FormatModChange(ModChange c)
  {
    var removed = MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.removed", "removed");
    var added = MiniLocalizedText.BuildPlaceholder("profilemod.modschanged.added", "added");

    return c.Type switch
    {
      ModChangeType.Added =>
        $"<color=#66BB6A>+ {c.Name} {c.NewVersion} ({added})</color>",
      ModChangeType.Removed =>
        $"<color=#EF5350>- {c.Name} {c.OldVersion} ({removed})</color>",
      ModChangeType.Updated =>
        $"<color=#FFA726>~ {c.Name} {c.OldVersion} → {c.NewVersion}</color>",
      _ => string.Empty,
    };
  }

  private static string FormatModChangePlain(ModChange c) => c.Type switch
  {
    ModChangeType.Added => $"+ {c.Name} {c.NewVersion}",
    ModChangeType.Removed => $"- {c.Name} {c.OldVersion}",
    ModChangeType.Updated => $"~ {c.Name} {c.OldVersion} -> {c.NewVersion}",
    _ => string.Empty,
  };

  private void LoadProfile(IReadOnlyProfile profile)
  {
    ProfileFileSystem.EnableProfilePaths(profile);
    ProfileSystem.LoadProfile(profile);
    Logger.LogInfo($"Loading profile {profile.Name}");
    if (profile.DirectoryPath is { } path)
    {
      ProfileFileSystem.SaveModsListToProfile(path);
      BetaBackupManager.Instance.BackupProfile(path);
    }
    _screen.Play.interactable = false;
    try
    {
      SimpleOptions.Instance.LastProfileId = profile.Id;
      SimpleOptions.Instance.Save();
    }
    catch (Exception ex)
    {
      Logger.LogWarning(ex);
    }
    SceneManager.LoadSceneAsync("PreMainMenu", LoadSceneMode.Single);
  }
}

public class NonWindowClickManager : MonoBehaviour
{
  private Button? _button;

  public event Action? OnClick;

  private void Start()
  {
    _button = GetComponent<Button>();
    _button.onClick.AddListener(() => OnClick?.Invoke());
  }
}
