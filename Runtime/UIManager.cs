using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Pond
{
    /// <summary>
    /// UI管理器
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    public class UIManager : MonoBehaviour
    {
        private Canvas rootCanvas;
        private IPanelFactory panelLoader;
        private readonly PanelStack panelStack = new();

        private readonly Dictionary<PanelKey, IPanel> panelDict = new();

        public event Action onPanelSortChanged;
        public event Action onHierarchyVisibilityChanged;

        private void Awake()
        {
            rootCanvas = GetComponent<Canvas>();
            DontDestroyOnLoad(gameObject);
            panelStack.onPanelSortChanged += OnPanelSortChanged;
            panelStack.onHierarchyVisibilityChanged += OnHierarchyVisibilityChanged;
        }

        private void LateUpdate()
        {
            panelStack.FlushIfDirty();
        }

        private void OnDestroy()
        {
            panelStack.onPanelSortChanged -= OnPanelSortChanged;
            panelStack.onHierarchyVisibilityChanged -= OnHierarchyVisibilityChanged;
        }

        public void SetPanelFactory(IPanelFactory panelLoader)
        {
            if (panelLoader == null)
            {
                Debug.LogError($"[{nameof(UIManager)}] 設定的panelFactory為null");
                return;
            }
            this.panelLoader = panelLoader;
        }

        public T GetPanel<T>(string name = null)
            where T : IPanel
        {
            name ??= typeof(T).Name;
            if (panelDict.TryGetValue(new PanelKey(typeof(T), name), out var panel))
            {
                return (T)panel;
            }
            return default;
        }

        private IPanel CreatePanel<T>()
            where T : IPanel
        {
            if (panelLoader == null)
            {
                Debug.LogError($"[{nameof(UIManager)}] panelFactory為null, 無法建立Panel");
                return default;
            }
            return panelLoader.CreatePanel<T>();
        }

        public T OpenPanel<T>(string name = null)
            where T : IPanel
        {
            name ??= typeof(T).Name;
            var panelKey = new PanelKey(typeof(T), name);
            if (panelDict.TryGetValue(panelKey, out var panel))
            {
                return (T)panel;
            }

            panel = CreatePanel<T>();
            if (panel == null)
            {
                Debug.LogError(
                    $"[{nameof(UIManager)}] Panel建立失敗 - Type: {typeof(T).Name}, Name: {name}"
                );
                return default;
            }
            panel.name = name;
            panel.SetParent(rootCanvas.transform);
            panelDict.Add(new PanelKey(typeof(T), name), panel);
            panelStack.AddPanel(panel);
            return (T)panel;
        }

        public void ClosePanel<T>(string name = null)
            where T : IPanel
        {
            name ??= typeof(T).Name;
            var key = new PanelKey(typeof(T), name);
            if (!panelDict.TryGetValue(key, out var panel))
            {
                Debug.LogWarning(
                    $"[{nameof(UIManager)}] 找不到Panel, 無法關閉 - Type: {typeof(T).Name}, Name: {name}"
                );
                return;
            }
            ClosePanel(panel, key);
        }

        public void ClosePanel(IPanel panel)
        {
            if (panel == null)
            {
                Debug.LogWarning($"[{nameof(UIManager)}] Panel is null, 無法關閉Panel");
                return;
            }
            ClosePanel(panel, new PanelKey(panel.GetType(), panel.name));
        }

        private void ClosePanel(IPanel panel, PanelKey key)
        {
            panelStack.RemovePanel(panel);
            panelDict.Remove(key);
            DestroyPanel(panel);
        }

        private void DestroyPanel(IPanel panel)
        {
            if (panel == null)
                return;
            if (panelLoader == null)
            {
                Debug.LogError($"[{nameof(UIManager)}] panelFactory為null, 無法銷毀Panel");
                return;
            }
            panelLoader.DestroyPanel(panel);
        }

        public void SendCloseRequestToFocusedPanel()
        {
            var sortedPanels = panelStack.GetSortedPanels();
            var focusedPanel = sortedPanels.LastOrDefault(p => p.isFocusable);
            if (focusedPanel != null)
            {
                focusedPanel.OnCloseRequest();
            }
        }

        public IReadOnlyList<IPanel> GetSortedPanels()
        {
            return panelStack.GetSortedPanels();
        }

        private void OnPanelSortChanged()
        {
            onPanelSortChanged?.Invoke();
        }

        private void OnHierarchyVisibilityChanged()
        {
            onHierarchyVisibilityChanged?.Invoke();
        }

        private class PanelKey : IEquatable<PanelKey>
        {
            public Type type { get; }
            public string name { get; }

            public PanelKey(Type type, string name)
            {
                this.type = type;
                this.name = name;
            }

            public override bool Equals(object obj) => Equals(obj as PanelKey);

            public override int GetHashCode() => HashCode.Combine(type, name);

            public bool Equals(PanelKey other)
            {
                if (other == null)
                    return false;
                if (ReferenceEquals(this, other))
                    return true;
                return type == other.type && name == other.name;
            }
        }
    }
}
