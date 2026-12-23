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

  internal Reader(RectTransform overlay, Action close)
  {
    Paint(overlay, new Color(0, .04f, .09f, .84f));
    _book = Box(overlay, "Guide", 0, 0, 1780, 968);
    _book.anchorMin = _book.anchorMax = _book.pivot = new Vector2(.5f, .5f);
    Paint(_book, Panel);
    Label(Box(_book, "Title", 24, 21, 322, 66), T("Orb Guide", "Шаропедия"), 48, Gold);
    Action(Box(_book, "Close", 1598, 24, 154, 60), T("Close", "Закрыть"), close);
    OpenChapter(_chapter);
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
    try
    {
      foreach (var item in GuideApi.Chapters[id].Entries()) _entries.Add(item);
    }
    catch (Exception e)
    {
      Plugin.Log.LogError($"Failed to load {id}. {e}");
    }
    DrawChapter();
  }

  private string Group(GuideEntry entry) => _bySource ? entry.Source : entry.Category;

  private void DrawChapter()
  {
    Clear(_chapterPanel);
    var root = _chapterPanel = Box(_book, "Chapter", 0, 0, 1780, 968);
    var tabs = GuideApi.Chapters.ToArray();
    var start = Array.FindIndex(tabs, t => t.Key == _chapter) / 5 * 5;
    var width = tabs.Length <= 5 ? 1190 / tabs.Length : 205;
    if (tabs.Length > 5)
    {
      Action(Box(root, "Previous", 1410, 24, 68, 60), "<", () => OpenChapter(tabs[(start + tabs.Length - 1) % tabs.Length].Key));
      Action(Box(root, "Next", 1488, 24, 68, 60), ">", () => OpenChapter(tabs[start + 5 >= tabs.Length ? 0 : start + 5].Key));
    }
    int index = 0;
    foreach (var (id, chapter) in tabs.Skip(start).Take(5))
      Action(Box(root, id, 370 + index++ * width, 24, width - 12, 60), chapter.Title(),
        () => OpenChapter(id), _chapter == id ? Accent : Tile);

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
      var count = _entries.Count(e => (!_skipped || e.Skipped) && (group == null || Group(e) == group));
      Action(Box(list, "Group", 9, 9 + position * 86, 304, 78), $"{group ?? T("All", "Все")}   {count}",
        () => { _group = group; DrawChapter(); }, _group == group ? Accent : Panel);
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
        && e.Name.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
      .GroupBy(Group)
      .SelectMany(group => group.OrderBy(e => e.Name, StringComparer.CurrentCultureIgnoreCase)).ToList();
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
      Action(cell, "", () => Select(entry, cell));
      if (entry.Icon) Icon(Box(cell, "Icon", 64, 8, 66, 66), entry.Icon);
      Label(Box(cell, "Name", 6, 74, 182, 48), entry.Name, 26);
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

  private void Select(GuideEntry entry, RectTransform cell)
  {
    if (_selected != null) _selected.color = Tile;
    _selected = cell.GetComponent<ProceduralImage>();
    _selected.color = Accent;
    Clear(_detail);
    var panel = _detail = Box(_book, "Details", 1200, 114, 552, 826);
    Paint(panel, Ink);
    Icon(Box(panel, "Illustration", 205, 26, 142, 142), entry.Icon);
    Label(Box(panel, "Name", 16, 179, 520, 82), entry.Name, 42, Gold);
    Label(Box(panel, "Source", 20, 264, 512, 60), $"{entry.Source}  /  {entry.Category}", 28, Muted);
    string text;
    try { text = entry.Description(); }
    catch (Exception e)
    {
      Plugin.Log.LogWarning(e);
      text = T("Description unavailable", "Описание недоступно");
    }
    if (entry.Skipped)
      text = $"<color=#FFD77B>{T("Skipped this run. May appear again.", "Пропущена в этом забеге. Может выпасть снова.")}</color>\n\n{text}";
    if (entry.Owned)
      text = $"<color=#85FF99>{T("In your inventory", "В инвентаре")}</color>\n\n{text}";
    var content = Scroll(Box(panel, "Description", 24, 342, 504, 454), 454);
    var label = Label(content, Readable(text), 31, align: TextAlignmentOptions.TopLeft);
    label.enableAutoSizing = false;
    label.enableWordWrapping = true;
    label.overflowMode = TextOverflowModes.Overflow;
    content.sizeDelta = new Vector2(504, Mathf.Max(454, label.preferredHeight + 20));
    if (content.rect.height > 454)
      AddScrollbar(panel, content.parent.GetComponent<ScrollRect>());
  }

  // Tooltip styles include dark ink intended for parchment. Keep sprite tags and highlight keywords.
  private static string Readable(string text)
  {
    return Regex.Replace(text ?? "", "<style=[^>]+>", "<color=#91E6BE>")
      .Replace("</style>", "</color>").Replace("<sprite name=\"BULLET\">", "- ");
  }
}
