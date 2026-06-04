using System;
using UnityEngine;
using UnityEngine.UI;

namespace Pond
{
    [RequireComponent(typeof(Canvas))]
    [RequireComponent(typeof(GraphicRaycaster))]
    public abstract class PanelBase : MonoBehaviour, IPanel
    {
        public abstract bool isFullPanel { get; }
        public abstract int sortingLayer { get; }
        public virtual bool isFocusable => true;
        protected bool isVisible = true;

        // 留給子類別呼叫
        public event Action<IPanel> onBlockVisibilityChanged;
        public event Action<PanelBase> onCloseRequest;

        public virtual bool isBlockVisibility
        {
            get { return isFullPanel && isVisible; }
        }

        public virtual int siblingIndex
        {
            get => transform.GetSiblingIndex();
            set => transform.SetSiblingIndex(value);
        }

        public virtual int sortingOrder
        {
            get { return canvas.sortingOrder; }
            set
            {
                canvas.overrideSorting = true;
                canvas.sortingOrder = value;
            }
        }

        private Canvas _canvas;
        protected Canvas canvas
        {
            get
            {
                if (_canvas == null)
                {
                    _canvas = GetComponent<Canvas>();
                }
                return _canvas;
            }
        }

        private GraphicRaycaster _graphicRaycaster;
        protected GraphicRaycaster graphicRaycaster
        {
            get
            {
                if (_graphicRaycaster == null)
                {
                    _graphicRaycaster = GetComponent<GraphicRaycaster>();
                }
                return _graphicRaycaster;
            }
        }

        public virtual void SetVisible(bool isVisible)
        {
            this.isVisible = isVisible;
            canvas.enabled = isVisible;
            graphicRaycaster.enabled = isVisible;
        }

        public void SetParent(Transform parent)
        {
            transform.SetParent(parent, false);
        }

        public virtual void OnCloseRequest()
        {
            onCloseRequest?.Invoke(this);
        }
    }
}
