using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ProfileMod.Component;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static OrbGuide.Catalog;
using static OrbGuide.Widgets;

namespace OrbGuide;

internal sealed class Reader
{
  private const int PageSize = 20;
  private readonly RectTransform _book;
  private RectTransform? _chapterPanel, _results, _detail;
  private string _chapter = "relics";
  private List<GuideEntry> _entries = [];
  private string _query = "";
  private string? _group;
  private bool _bySource, _skipped;
  private ProceduralImage? _selected;
  private Color _previousColor;
  private RectTransform? _options;

  internal Reader(RectTransform overlay, Action close)
  {
    Paint(overlay, new Color(0, .04f, .09f, .84f));
    _book = Box(overlay, "Guide", 0, 0, 1780, 968);
    _book.anchorMin = _book.anchorMax = _book.pivot = new Vector2(.5f, .5f);
    Frame(Paint(_book, Panel), Line, 4);
    Label(Box(_book, "Title", 24, 21, 322, 66), T("Orb Guide", "Шаропедия"), 48, Gold);
    Rule(_book, 24, 96, 1728, Line);
    var menu = Box(_book, "Menu", 1518, 24, 64, 60);
    Action(menu, "", Settings);
    for (int i = 0; i < 3; i++) Rule(menu, 15, 16 + 12 * i, 34, Gold, 5);
    Action(Box(_book, "Close", 1598, 24, 154, 60), T("Close", "Закрыть"), close);
    OpenChapter(_chapter);
  }

  private void Index()
  {
    var shade = _options = Fill(_book, "Index");
    Action(shade, "", () => Clear(shade), new Color(0, 0, 0, .65f));
    var ids = GuideApi.ChapterIds;
    int height = ((ids.Length + 2) / 3) * 96;
    int visible = Math.Min(672, height);
    var panel = Box(shade, "Panel", 350, 98, 1080, visible + 130);
    Frame(Paint(panel, Panel), Line);
    Label(Box(panel, "Title", 32, 12, 1016, 70), T("All chapters", "Все разделы"), 40, Gold);
    var list = Scroll(Box(panel, "List", 32, 86, 1016, visible), height);
    if (height > visible)
    {
      AddScrollbar(panel, list.parent.GetComponent<ScrollRect>(), 1054, 86);
      list.anchoredPosition = Vector2.up * Math.Min(height - visible, Array.IndexOf(ids, _chapter) / 3 * 96);
    }
    int i = 0;
    foreach (var id in ids)
    {
      var tab = Box(list, id, 10 + i % 3 * 336, 8 + i / 3 * 96, 324, 80);
      Action(tab, GuideApi.Chapters[id].Title(id), () =>
      {
        Clear(shade);
        OpenChapter(id);
      }, _chapter == id ? Accent : Tile);
      if (_chapter == id) Rule(tab, 0, 76, 324, Gold, 4);
      i++;
    }
  }

  private void Settings()
  {
    var shade = _options = Fill(_book, "GuideOptions");
    // Intercept outside clicks while the options menu is visible.
    Action(shade, "", () => Clear(shade), new Color(0, 0, 0, .45f));
    var panel = Box(shade, "Settings", 1152, 98, 600, 272);
    Frame(Paint(panel, Panel), Line);
    Label(Box(panel, "Title", 24, 12, 552, 58), T("Spoilers", "Спойлеры"), 38, Gold);
    Label(Box(panel, "Note", 28, 72, 544, 92),
      T("This setting only affects the guide in this profile. Game progress stays the same.",
        "Только для справочника в этом профиле. Прогресс игры не изменится."), 30, Muted);
    Action(Box(panel, "ToggleAll", 24, 180, 552, 66),
      Discoveries.ShowAll ? T("Hide undiscovered entries", "Скрыть неоткрытое") :
        T("Show everything in the guide", "Показать всё в справочнике"), () =>
      {
        Discoveries.Toggle();
        Clear(shade);
        _query = "";
        DrawChapter();
      }, Accent);
  }

  internal bool DismissSettings()
  {
    if (_options == null || !_options.gameObject.activeSelf) return false;
    Clear(_options);
    return true;
  }

  private static void Clear(RectTransform? panel)
  {
    if (panel == null) return;
    panel.gameObject.SetActive(false);
    UnityEngine.Object.Destroy(panel.gameObject);
  }

  private void OpenChapter(string id)
  {
    _chapter = id;
    _query = "";
    _bySource = _skipped = false;
    _group = null;
    _entries = [];
    foreach (var provider in GuideApi.Chapters[id].Providers.ToArray())
    {
      try
      {
        foreach (var item in provider())
          if (item != null) _entries.Add(item);
      }
      catch (Exception e)
      {
        Plugin.Log.LogError($"Failed to load {id} from {provider.Method.DeclaringType}. {e}");
      }
    }
    DrawChapter();
  }

  private string Group(GuideEntry entry) => _bySource ? entry.Source : entry.Category;

  private void DrawChapter()
  {
    Clear(_chapterPanel);
    var root = _chapterPanel = Box(_book, "Chapter", 0, 0, 1780, 968);
    var ids = GuideApi.ChapterIds;
    var start = Math.Min(Array.IndexOf(ids, _chapter) / 4 * 4, Math.Max(0, ids.Length - 4));
    int index = 0;
    foreach (var id in ids.Skip(start).Take(4))
    {
      var tab = Box(root, id, 370 + index++ * 218, 24, 206, 60);
      Action(tab, GuideApi.Chapters[id].Title(id), () => OpenChapter(id), _chapter == id ? Accent : Panel);
      if (_chapter == id) Rule(tab, 0, 58, 206, Gold, 4);
    }
    Action(Box(root, "Index", 1242, 24, 260, 60), T("All chapters", "Все разделы"), Index);

    void Mode(bool source)
    {
      _bySource = source;
      _group = null;
      DrawChapter();
    }

    Action(Box(root, "Categories", 24, 114, 198, 60), T("Categories", "Категории"), () => Mode(false), _bySource ? Tile : Accent);
    Action(Box(root, "Mods", 230, 114, 116, 60), T("Mods", "Моды"), () => Mode(true), _bySource ? Accent : Tile);
    var groups = _entries.Select(Group).Distinct().ToList();
    var list = Scroll(Box(root, "Groups", 24, 190, 322, 750), 18 + 86 * (groups.Count + 1));
    void Filter(string? group, int position)
    {
      var items = _entries.Where(e => (!_skipped || e.Skipped) && (group == null || Group(e) == group)).ToList();
      var count = items.Count(e => e.Discovered);
      var row = Box(list, "Group", 9, 9 + position * 86, 304, 78);
      Action(row, "", () => { _group = group; DrawChapter(); }, _group == group ? Accent : Panel);
      Label(Box(row, "Label", 8, 1, 288, 46), group ?? T("All", "Все"), 29, _group == group ? Gold : Color.white);
      Label(Box(row, "Progress", 8, 44, 288, 30), $"{count} / {items.Count}", 24, Muted);
    }
    Filter(null, 0);
    for (int i = 0; i < groups.Count; i++) Filter(groups[i], i + 1);
    list.anchoredPosition = new Vector2(0, Mathf.Clamp(86 * groups.IndexOf(_group!), 0, Mathf.Max(0, list.rect.height - 750)));

    var run = _chapter == "relics" && Plugin.InRun;
    var search = Box(root, "Search", 370, 114, run ? 464 : 806, 60);
    Search(search, T("Search by name", "Найти по названию"), value =>
    {
      _query = value;
      DrawPage(0);
    });
    search.GetComponent<TMP_InputField>().SetTextWithoutNotify(_query);
    if (run)
      Action(Box(root, "Skipped", 846, 114, 330, 60),
        $"{T("Skipped", "Пропущенные")}   {_entries.Count(e => e.Skipped)}",
        () => { _skipped = !_skipped; _group = null; DrawChapter(); }, _skipped ? Accent : Tile);
    DrawPage(0);
  }

  private void DrawPage(int page)
  {
    Clear(_results);
    Clear(_detail);
    _selected = null;
    var query = _query.Trim();
    var matches = _entries.Where(e => (!_skipped || e.Skipped) && (_group == null || Group(e) == _group)
        && (query.Length == 0 || (e.Visible && e.Name.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)))
      .GroupBy(Group)
      .SelectMany(group => group.OrderBy(e => e.Visible ? e.Name : "", StringComparer.CurrentCultureIgnoreCase))
      .OrderByDescending(e => e.Visible).ToList();
    var root = _results = Box(_book, "Results", 370, 190, 806, 750);
    if (matches.Count == 0)
    {
      Label(Fill(root, "Empty"), _skipped ? T("No skipped relics here", "Здесь нет пропущенных реликвий") :
        T("No matching entries", "Ничего не найдено"), 30, Muted);
      return;
    }

    var pages = (matches.Count + PageSize - 1) / PageSize;
    var current = (page + pages) % pages;
    int index = 0;
    foreach (var entry in matches.Skip(current * PageSize).Take(PageSize))
    {
      var cell = Box(root, "Entry", index % 4 * 204, index / 4 * 136, 194, 126);
      Action(cell, "", () => Select(entry, cell), entry.Visible ? Tile : Ink);
      if (entry.Visible)
      {
        if (entry.Icon) Icon(Box(cell, "Icon", 64, 8, 66, 66), entry.Icon);
        Label(Box(cell, "Name", 6, entry.Icon ? 74 : 10, 182, entry.Icon ? 48 : 106), entry.Name, entry.Icon ? 26 : 31);
      }
      else
        Padlock(Box(cell, "Lock", 76, 42, 42, 42), Line);
      if (entry.Skipped || entry.Owned)
        Paint(Box(cell, "Marker", 162, 12, 18, 18), entry.Skipped ? Gold : new Color(.52f, 1, .6f), false);
      if (index++ == 0) Select(entry, cell);
    }

    if (pages > 1)
    {
      Action(Box(root, "PreviousPage", 0, 690, 132, 60), "<", () => DrawPage(current - 1));
      Action(Box(root, "NextPage", 674, 690, 132, 60), ">", () => DrawPage(current + 1));
    }
    Label(Box(root, "Count", 138, 690, 530, 60),
      $"{current + 1} / {pages}      {T("Entries", "Записей")}   {matches.Count}", 26, Muted);
  }

  private void Select(GuideEntry entry, RectTransform cell, bool preview = false)
  {
    if (_selected != null)
    {
      Frame(_selected, Line, 0);
      _selected.color = _previousColor;
      var previousLock = _selected.GetComponentInChildren<LockIcon>();
      if (previousLock != null) previousLock.color = Line;
    }
    _selected = cell.GetComponent<ProceduralImage>();
    _previousColor = _selected.color;
    _selected.color = Accent;
    Frame(_selected, Gold);
    var selectedLock = cell.GetComponentInChildren<LockIcon>();
    if (selectedLock != null) selectedLock.color = Gold;
    Clear(_detail);
    var panel = _detail = Box(_book, "Details", 1200, 114, 552, 826);
    Frame(Paint(panel, Ink), Line);
    if (!entry.Visible && !preview)
    {
      LockedCard(panel, entry, cell);
      return;
    }
    Icon(Box(panel, "Illustration", 205, 26, 142, 142), entry.Icon);
    Label(Box(panel, "Name", 16, 179, 520, 82), entry.Name, 42, Gold);
    Label(Box(panel, "Source", 20, 264, 512, 60), $"{entry.Source}  /  {entry.Category}", 28, Muted);
    Rule(panel, 28, 324, 496, Line, 2);
    var partial = entry.PartialDescription != null && !Discoveries.ShowAll && !preview;
    var footer = preview || partial;
    if (footer)
      Action(Box(panel, "Spoiler", 38, 734, 476, 64),
        preview ? T("Hide spoiler", "Скрыть спойлер") : T("Reveal description", "Показать описание"),
        () => Select(entry, cell, !preview), Accent);
    string text;
    try { text = partial ? entry.PartialDescription!() : entry.Description(); }
    catch (Exception e)
    {
      Plugin.Log.LogWarning(e);
      text = T("Description unavailable", "Описание недоступно");
    }
    if (entry.Skipped)
      text = $"<color=#FFD77B>{T("Skipped this run. May appear again.", "Пропущена в этом забеге. Может выпасть снова.")}</color>\n\n{text}";
    if (entry.Owned)
      text = $"<color=#85FF99>{T("In your inventory", "В инвентаре")}</color>\n\n{text}";
    var height = footer ? 370 : 454;
    var content = Scroll(Box(panel, "Description", 24, 342, 504, height), height);
    var label = Label(content, Readable(text), 31, align: TextAlignmentOptions.TopLeft);
    label.enableAutoSizing = false;
    label.enableWordWrapping = true;
    label.overflowMode = TextOverflowModes.Overflow;
    content.sizeDelta = new Vector2(504, Mathf.Max(height, label.preferredHeight + 20));
    if (content.rect.height > height)
      AddScrollbar(panel, content.parent.GetComponent<ScrollRect>());
  }

  private void LockedCard(RectTransform panel, GuideEntry entry, RectTransform cell)
  {
    Padlock(Box(panel, "Lock", 213, 124, 126, 126), Gold);
    Label(Box(panel, "Title", 20, 286, 512, 76), T("Undiscovered", "Ещё не открыто"), 42, Gold);
    var hint = _chapter switch
    {
      "relics" => T("Collect this relic during a run.", "Получите эту реликвию в забеге."),
      "orbs" => T("Add this orb to your deck.", "Добавьте этот шар в колоду."),
      "monsters" => T("Meet this monster during a run.", "Встретьте этого монстра в забеге."),
      "classes" => T("Unlock this class in character selection.", "Откройте класс на экране выбора персонажа."),
      "challenges" => T("Unlock this challenge in Custom Start.", "Откройте это испытание для своей игры."),
      "scenarios" => T("Visit this event during a run.", "Встретьте это событие в забеге."),
      "statuses" => T("Discover this status when it appears on you or an enemy.",
        "Статус откроется, когда появится у вас или у врага."),
      _ => T("This entry is still hidden.", "Эта запись пока скрыта.")
    };
    Label(Box(panel, "Hint", 42, 362, 468, 124), hint, 32);
    if (entry.Skipped)
      Label(Box(panel, "Skipped", 28, 495, 496, 66), T("Skipped this run", "Пропущена в этом забеге"), 28, Gold);
    Action(Box(panel, "Spoiler", 64, 588, 424, 72), T("Reveal spoiler", "Показать спойлер"),
      () => Select(entry, cell, true), Accent);
    Label(Box(panel, "Note", 38, 680, 476, 85),
      T("Hidden again when you leave this card.", "При выходе из карточки запись снова скроется."), 27, Muted);
  }

  // Tooltip styles include dark ink intended for parchment. Keep sprite tags and highlight keywords.
  private static string Readable(string text)
  {
    return Regex.Replace(text ?? "", "<style=[^>]+>", "<color=#91E6BE>")
      .Replace("</style>", "</color>").Replace("<sprite name=\"BULLET\">", "- ");
  }
}
