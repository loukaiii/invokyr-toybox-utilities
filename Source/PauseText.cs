using System;
using System.Collections.Generic;
using _200_Dev.UI.StartMenu;
using HarmonyLib;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;
using Registry = System.Tuple<System.Collections.Generic.SortedDictionary<string, System.Func<string>>, System.Action>;

namespace Invokyr
{
    internal static class PauseText
    {
        // Only framework types cross assembly boundaries. The first registrant owns the UI hooks.
        private const string Key = "loukaiii.invokyr.pause.v1";
        private static Registry Shared => AppDomain.CurrentDomain.GetData(Key) as Registry;
        private static PauseMenu _menu;
        private static TextMeshProUGUI _label;
        private static Action<string> _warn;

        internal static Action Register(string id, string title, Action<PauseLines> render, Action<string> warn)
        {
            var registry = Shared;
            if (registry == null)
            {
                var hooks = new Harmony(Key);
                try
                {
                    _warn = warn;
                    hooks.Patch(AccessTools.DeclaredMethod(typeof(PauseMenu), nameof(PauseMenu.OnToggle), Type.EmptyTypes),
                        postfix: new HarmonyMethod(typeof(PauseText), nameof(Open)));
                    hooks.Patch(AccessTools.DeclaredMethod(typeof(PauseMenu), nameof(PauseMenu.OnUntoggle), Type.EmptyTypes),
                        prefix: new HarmonyMethod(typeof(PauseText), nameof(Close)));
                    registry = new Registry(new SortedDictionary<string, Func<string>>(StringComparer.Ordinal), Refresh);
                    AppDomain.CurrentDomain.SetData(Key, registry);
                }
                catch (Exception ex)
                {
                    hooks.UnpatchSelf();
                    warn("Pause menu text unavailable. " + ex.Message);
                    return null;
                }
            }

            string key = title + "\n" + id;
            Func<string> provider = () =>
            {
                var rows = new PauseLines();
                try { render(rows); }
                catch (Exception ex) { warn("Could not read pause reminders. " + ex.Message); }
                return rows.ToString();
            };
            var entries = registry.Item1;
            entries[key] = provider;
            registry.Item2();
            return () =>
            {
                if (!entries.TryGetValue(key, out var current) || current != provider) return;
                entries.Remove(key);
                registry.Item2();
                if (entries.Count > 0) return;
                AppDomain.CurrentDomain.SetData(Key, null);
                new Harmony(Key).UnpatchSelf();
            };
        }

        private static void Open(PauseMenu __instance)
        {
            _menu = __instance;
            Refresh();
        }

        private static void Close()
        {
            _menu = null;
            if (_label) _label.gameObject.SetActive(false);
        }

        private static void Refresh()
        {
            try
            {
                var entries = Shared.Item1;
                if (entries.Count == 0)
                {
                    Close();
                    if (_label) UnityEngine.Object.Destroy(_label.gameObject);
                    _label = null;
                    _warn = null;
                    return;
                }
                if (!_menu || !_menu.canvasGroup) return;
                string text = PauseLines.Combine(entries);
                if (text.Length == 0)
                {
                    if (_label) _label.gameObject.SetActive(false);
                    return;
                }
                var parent = _menu.canvasGroup.transform;
                if (!_label)
                {
                    var go = new GameObject("Invokyr mod shortcuts", Il2CppType.Of<RectTransform>());
                    go.SetActive(false);
                    go.transform.SetParent(parent, false);
                    _label = go.AddComponent(Il2CppType.Of<TextMeshProUGUI>()).Cast<TextMeshProUGUI>();
                    _label.raycastTarget = false;
                    _label.alignment = TextAlignmentOptions.BottomRight;
                    _label.enableAutoSizing = true;
                    _label.fontSizeMin = 15;
                    _label.fontSizeMax = 22;
                    _label.textWrappingMode = TextWrappingModes.NoWrap;
                    _label.overflowMode = TextOverflowModes.Ellipsis;
                }
                var rect = _label.rectTransform;
                if (rect.parent != parent) rect.SetParent(parent, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
                rect.anchoredPosition = new Vector2(-154, 44);
                rect.sizeDelta = new Vector2(460, 196);
                var sample = _menu.lastSavedText;
                if (sample && sample.font)
                {
                    _label.font = sample.font;
                    _label.fontSharedMaterial = sample.fontSharedMaterial;
                }
                _label.text = text;
                _label.gameObject.SetActive(true);
            }
            catch (Exception ex)
            {
                if (_label) _label.gameObject.SetActive(false);
                _warn?.Invoke("Could not display pause reminders. " + ex.Message);
            }
        }
    }
}
