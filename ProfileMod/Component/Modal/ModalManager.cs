using System;
using System.Collections.Generic;
using ProfileMod.Utils;
using UnityEngine;

namespace ProfileMod.Component.Modal;

public class ModalManager : MonoBehaviour
{
    public static ModalManager Instance => CanvasManager.Instance.ModalManager;
    public const string TextPlaceholder = "This is a text placeholder.";

    internal CanvasGroup? Pages { get; set; }

    private void OnEnable()
    {
        if (Pages != null) Pages.interactable = false;
    }

    private void OnDisable()
    {
        if (Pages != null) Pages.interactable = true;
    }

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

        (_shell, _content) = UI.Dialogs.CreateShell(transform);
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
            ProfileModPlugin.Logger.LogError($"ModalManager.Register: Prefab for {id} is null.");
            return;
        }

        Register(id, new TVariant(), prefab);
    }

    public void Register(string id, ModalVariant variant, IRefResource<GameObject>? prefab = null)
    {
        if (string.IsNullOrEmpty(id))
        {
            ProfileModPlugin.Logger.LogError("ModalManager.Register: id is empty.");
            return;
        }

        if (variant == null)
        {
            ProfileModPlugin.Logger.LogError($"ModalManager.Register: variant for {id} is null.");
            return;
        }

        if (_registrations.ContainsKey(id))
        {
            ProfileModPlugin.Logger.LogError($"ModalManager.Register: Modal variant {id} already registered.");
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
            ProfileModPlugin.Logger.LogError($"ModalManager.Show: Modal variant {id} not registered.");
            return null;
        }

        if (registration.Variant is not TVariant variant)
        {
            ProfileModPlugin.Logger.LogError($"ModalManager.Show: Modal variant {id} has incompatible type.");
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
        Width = UI.Dialogs.Width;
        Height = UI.Dialogs.Height;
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
                ProfileModPlugin.Logger.LogError($"ModalManager.Bind: Prefab for {id} is null.");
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
                ProfileModPlugin.Logger.LogError($"ModalManager.Bind: Modal variant {id} not found in Content.");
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