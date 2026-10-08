using System;
using System.Collections.Generic;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Component.Modal;

public class ModalManager : MonoBehaviour
{
    public static ModalManager Instance => CanvasManager.Instance.ModalManager;
    public const string TextPlaceholder = "This is a text placeholder.";

    private bool _initialized;
    private readonly Dictionary<string, ModalRegistration> _registrations = new();
    private RectTransform? _shell;
    private RectTransform? _content;
    private ModalVariant? _current;

    public float Width
    {
        get => _shell != null ? _shell.rect.width : -1f;
        set
        {
            if (_shell != null)
                _shell.sizeDelta = new Vector2(value, _shell.sizeDelta.y);
        }
    }

    public float Height
    {
        get => _shell != null ? _shell.rect.height : -1f;
        set
        {
            if (_shell != null)
                _shell.sizeDelta = new Vector2(_shell.sizeDelta.x, value);
        }
    }

    public void Init()
    {
        if (_initialized)
            return;

        var shellTransform = transform.Find("Shell");
        if (shellTransform == null)
        {
            ProfileMod.Logger.LogError("ModalManager: Shell not found.");
            return;
        }

        _shell = shellTransform.GetComponent<RectTransform>();
        if (_shell == null)
        {
            ProfileMod.Logger.LogError("ModalManager: Shell RectTransform not found.");
            return;
        }
        
        var shellBackground = shellTransform.Find("Background");
        if (shellBackground != null)
        {
            var img = shellBackground.gameObject.AddComponent<ProceduralImage>();
            img.color = ColorUtility.TryParseHtmlString("#D4D4D4", out var color1) ? color1 : Color.white;
            img.borderColor = ColorUtility.TryParseHtmlString("#303030", out var color2) ? color2 : Color.black;
            img.borderWidth = 2.5f;
            img.cornerSegments = 20;
            img.borderRadius = 30;
        }

        var contentTransform = shellTransform.Find("Content");
        if (contentTransform == null)
        {
            ProfileMod.Logger.LogError("ModalManager: Shell/Content not found.");
            return;
        }

        _content = contentTransform.GetComponent<RectTransform>();
        if (_content == null)
        {
            ProfileMod.Logger.LogError("ModalManager: Shell/Content RectTransform not found.");
            return;
        }

        _initialized = true;

        foreach (var (id, registration) in _registrations)
            Bind(id, registration);
    }

    public void Register<TVariant>(string id) where TVariant : ModalVariant, new()
        => Register(id, new TVariant(), null);

    public void Register<TVariant>(string id, IRefResource<GameObject> prefab) where TVariant : ModalVariant, new()
    {
        if (prefab == null)
        {
            ProfileMod.Logger.LogError($"ModalManager.Register: Prefab for {id} is null.");
            return;
        }

        Register(id, new TVariant(), prefab);
    }

    public void Register(string id, ModalVariant variant, IRefResource<GameObject>? prefab = null)
    {
        if (string.IsNullOrEmpty(id))
        {
            ProfileMod.Logger.LogError("ModalManager.Register: id is empty.");
            return;
        }

        if (variant == null)
        {
            ProfileMod.Logger.LogError($"ModalManager.Register: variant for {id} is null.");
            return;
        }

        if (_registrations.ContainsKey(id))
        {
            ProfileMod.Logger.LogError($"ModalManager.Register: Modal variant {id} already registered.");
            return;
        }

        var registration = new ModalRegistration(variant, prefab);
        _registrations.Add(id, registration);

        if (_initialized)
            Bind(id, registration);
    }

    public ModalBuilder<TVariant> Builder<TVariant>(string id) where TVariant : ModalVariant
        => new ModalBuilder<TVariant>(this, id);

    public ModalVariant? Show(string id, Action<ModalVariant>? configure = null)
        => Show<ModalVariant>(id, configure);

    public TVariant? Show<TVariant>(string id, Action<TVariant>? configure = null) where TVariant : ModalVariant
    {
        if (!_initialized)
            Init();
        
        if (!_registrations.TryGetValue(id, out var registration))
        {
            ProfileMod.Logger.LogError($"ModalManager.Show: Modal variant {id} not registered.");
            return null;
        }

        if (registration.Variant is not TVariant variant)
        {
            ProfileMod.Logger.LogError($"ModalManager.Show: Modal variant {id} has incompatible type.");
            return null;
        }

        if (!variant.IsBound)
            Bind(id, registration);

        if (!variant.IsBound)
            return null;

        if (_current != null)
            Hide();

        configure?.Invoke(variant);
        variant.SetVisible(true);
        _current = variant;
        
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);
        
        return variant;
    }

    public void Hide()
    {
        if (gameObject.activeSelf)
            gameObject.SetActive(false);
        if (_current == null)
            return;

        var variant = _current;
        _current = null;
        variant.SetVisible(false);
        variant.Cleanup();
        Width = 500f;
        Height = 200f;
    }

    private void Bind(string id, ModalRegistration registration)
    {
        if (_content == null)
            return;

        if (registration.Variant.IsBound)
            return;

        GameObject root;

        if (registration.Prefab != null)
        {
            using var guard = registration.Prefab.Guarded();
            var prefab = guard.Asset;
            if (prefab == null)
            {
                ProfileMod.Logger.LogError($"ModalManager.Bind: Prefab for {id} is null.");
                return;
            }

            root = Instantiate(prefab, _content);
            root.name = id;
        }
        else
        {
            var child = _content.Find(id);
            if (child == null)
            {
                ProfileMod.Logger.LogError($"ModalManager.Bind: Modal variant {id} not found in Content.");
                return;
            }

            root = child.gameObject;
        }

        root.SetActive(false);
        registration.Variant.Bind(root);
    }

    private void OnDestroy()
    {
        Hide();
    }

    private sealed class ModalRegistration(ModalVariant variant, IRefResource<GameObject>? prefab)
    {
        public ModalVariant Variant { get; } = variant;
        public IRefResource<GameObject>? Prefab { get; } = prefab;
    }
}


public static class ModalManagerExtensions
{
    public static ModalBuilder<ModalDoneVariant> BuilderDone(this ModalManager manager) => manager.Builder<ModalDoneVariant>("Done");
    
    public static ModalBuilder<ModalChoiceVariant> BuilderChoice(this ModalManager manager) => manager.Builder<ModalChoiceVariant>("Choice");
}