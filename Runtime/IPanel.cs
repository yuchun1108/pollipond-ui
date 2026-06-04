using System;
using UnityEngine;

namespace Pond
{
    public interface IPanel
    {
        string name { get; set; }

        /// <summary>
        /// Panel的主要層級
        /// </summary>
        int sortingLayer { get; }

        /// <summary>
        /// Canvas的sorting order
        /// </summary>
        int sortingOrder { get; set; }

        bool isBlockVisibility { get; }

        int siblingIndex { get; set; }

        bool isFocusable { get; }

        void SetVisible(bool isVisible);

        void SetParent(Transform parent);

        event Action<IPanel> onBlockVisibilityChanged;

        void OnCloseRequest();
    }
}
