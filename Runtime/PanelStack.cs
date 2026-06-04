using System;
using System.Collections.Generic;

namespace Pond
{
    public class PanelStack
    {
        private readonly SortedDictionary<int, List<IPanel>> layerPanels = new();
        private readonly List<IPanel> sortedPanels = new();
        private bool isDirty;

        public event Action onPanelSortChanged;
        public event Action onHierarchyVisibilityChanged;

        public void AddPanel(IPanel panel)
        {
            int layer = panel.sortingLayer;
            if (!layerPanels.ContainsKey(layer))
            {
                layerPanels[layer] = new List<IPanel>();
            }
            if (layerPanels[layer].Contains(panel))
                return;
            layerPanels[layer].Add(panel);
            panel.onBlockVisibilityChanged += OnPanelBlockVisibilityChanged;
            isDirty = true;
        }

        public void RemovePanel(IPanel panel)
        {
            int layer = panel.sortingLayer;
            if (layerPanels.TryGetValue(layer, out var panels))
            {
                panels.Remove(panel);
                panel.onBlockVisibilityChanged -= OnPanelBlockVisibilityChanged;
            }
            isDirty = true;
        }

        public void FlushIfDirty()
        {
            if (!isDirty)
                return;
            isDirty = false;
            SortPanels();
            RefreshHierarchyVisibility();
        }

        private void SortPanels()
        {
            SetupSortedList();
            SyncPanelSiblingIndex();
            RefreshCanvasSortingOrder();
            onPanelSortChanged?.Invoke();
        }

        private void SetupSortedList()
        {
            sortedPanels.Clear();
            foreach (var panels in layerPanels.Values)
            {
                foreach (var panel in panels)
                {
                    if (panel != null)
                        sortedPanels.Add(panel);
                }
            }
        }

        private void SyncPanelSiblingIndex()
        {
            int index = 0;
            foreach (var panel in sortedPanels)
            {
                if (panel == null)
                    continue;
                if (panel.siblingIndex != index)
                    panel.siblingIndex = index;
                index++;
            }
        }

        private void RefreshCanvasSortingOrder()
        {
            int index;
            foreach (var panels in layerPanels.Values)
            {
                index = 0;
                foreach (var panel in panels)
                {
                    if (panel == null)
                        continue;
                    int sortingOrder = CalculateCanvasSortingOrder(panel.sortingLayer, index);
                    panel.sortingOrder = sortingOrder;
                    index++;
                }
            }
        }

        private void RefreshHierarchyVisibility()
        {
            bool isVisible = true;
            for (int i = sortedPanels.Count - 1; i >= 0; i--)
            {
                var panel = sortedPanels[i];
                if (panel == null)
                    continue;
                panel.SetVisible(isVisible);
                isVisible = isVisible && !panel.isBlockVisibility;
            }

            onHierarchyVisibilityChanged?.Invoke();
        }

        public IReadOnlyList<IPanel> GetSortedPanels()
        {
            FlushIfDirty();
            return sortedPanels.AsReadOnly();
        }

        private int CalculateCanvasSortingOrder(int layer, int siblingIndex)
        {
            return layer * 1000 + siblingIndex * 10;
        }

        private void OnPanelBlockVisibilityChanged(IPanel panel)
        {
            if (isDirty)
                return; // FlushIfDirty 會一併處理
            RefreshHierarchyVisibility();
        }
    }
}
