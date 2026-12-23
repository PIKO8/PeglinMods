using ProfileMod.Component.Modal;
using TMPro;
using UnityEngine;
using static ProfileMod.UI.Ui;

namespace ProfileMod.UI;

internal static class Dialogs
{
  internal const float Width = 800;
  internal const float Height = 440;

  internal static ModalManager Build(Transform parent, CanvasGroup pages)
  {
    var root = Fill(parent, "Modal");
    Paint(root, new Color(0, 0, 0, .68f), true);
    root.gameObject.SetActive(false);
    var manager = root.gameObject.AddComponent<ModalManager>();
    manager.Pages = pages;
    manager.Init();
    manager.Register<ModalDoneVariant>("Done");
    manager.Register<ModalChoiceVariant>("Choice");
    manager.Register<ModalDropdownVariant>("Dropdown");
    return manager;
  }

  internal static (RectTransform, RectTransform) CreateShell(Transform parent)
  {
    var shell = Center(parent, "Shell", Width, Height);
    Card(shell);
    var content = Fill(shell, "Content", 28, 20, 28, 22);
    foreach (var id in new[] { "Choice", "Done", "Dropdown" })
    {
      var variant = Fill(content, id);
      var heading = Fill(variant, "Heading", bottom: -60);
      heading.anchorMin = new Vector2(0, 1);
      Label(heading, "", 38, TextAlignmentOptions.Center, Leaf);
      if (id == "Dropdown")
      {
        var body = Fill(variant, "Content", 0, 64, 0, 72);
        Fields.Dropdown(Center(body, "Dropdown", 400, 60));
      }
      else
      {
        var message = Label(Fill(variant, "Message", 0, 64, 0, 76), "", 28,
          TextAlignmentOptions.Center, wrap: true);
        message.enableAutoSizing = true;
        message.fontSizeMin = 16;
        message.fontSizeMax = 28;
      }
      var buttons = Fill(variant, "Buttons", top: -60);
      buttons.anchorMax = new Vector2(1, 0);
      if (id == "Choice")
      {
        var cancel = Fill(buttons, "Cancel", right: 8);
        cancel.anchorMax = new Vector2(.5f, 1);
        ActionButton(cancel, Loc("panel.cancel", "Cancel"));
        var confirm = Fill(buttons, "Ok", left: 8);
        confirm.anchorMin = new Vector2(.5f, 0);
        ActionButton(confirm, "OK", true);
      }
      else ActionButton(Center(buttons, id == "Done" ? "Done" : "Ok", 220, 60), "OK", true);
    }
    return (shell, content);
  }
}
