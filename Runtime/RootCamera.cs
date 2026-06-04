using System.Linq;
using UnityEngine;

namespace Pond
{
    [RequireComponent(typeof(Camera))]
    public class RootCamera : MonoBehaviour
    {
        private new Camera camera;
        private UIManager uiManager;

        private void Awake()
        {
            camera = GetComponent<Camera>();
        }

        public void SetUIManager(UIManager _uiManager)
        {
            if (uiManager != null)
            {
                uiManager.onHierarchyVisibilityChanged -= OnHierarchyVisibilityChanged;
            }
            uiManager = _uiManager;
            if (uiManager != null)
            {
                uiManager.onHierarchyVisibilityChanged += OnHierarchyVisibilityChanged;
            }
        }

        private void OnDestroy()
        {
            if (uiManager != null)
            {
                uiManager.onHierarchyVisibilityChanged -= OnHierarchyVisibilityChanged;
            }
        }

        private void OnHierarchyVisibilityChanged()
        {
            var sortedPanels = uiManager.GetSortedPanels();
            bool hasAnyBlockVisibility = sortedPanels.Any(p => p != null && p.isBlockVisibility);
            camera.enabled = !hasAnyBlockVisibility;
        }
    }
}
