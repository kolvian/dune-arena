using UnityEngine;
using UnityEngine.UI;
using DuneArena.Resources;

namespace DuneArena.UI
{
    /// <summary>
    /// UI component that displays resource values.
    /// Implements IResourceObserver to react to resource changes (Observer pattern).
    /// </summary>
    public class ResourceDisplayUI : MonoBehaviour, IResourceObserver
    {
        [Header("UI References")]
        [SerializeField] private Text spiceText;
        [SerializeField] private Text powerText;

        [Header("Display Format")]
        [SerializeField] private string spiceFormat = "Spice: {0}";
        [SerializeField] private string powerFormat = "Power: {0}";

        private IResourceManager resourceManager;
        private bool hasTriedToSubscribe;

        private void Start()
        {
            SubscribeToResourceManager();
        }

        private void LateUpdate()
        {
            if (resourceManager == null && !hasTriedToSubscribe)
            {
                TryGetResourceManagerFromGameManager();
                if (resourceManager != null)
                {
                    SubscribeToResourceManager();
                    RefreshDisplay();
                    hasTriedToSubscribe = true;
                }
            }
        }

        private void OnDestroy()
        {
            UnsubscribeFromResourceManager();
        }

        public void OnResourceChanged(ResourceType resourceType, int oldValue, int newValue)
        {
            UpdateResourceDisplay(resourceType, newValue);
        }

        public void SetResourceManager(IResourceManager manager)
        {
            UnsubscribeFromResourceManager();
            resourceManager = manager;
            SubscribeToResourceManager();
            RefreshDisplay();
        }

        private void SubscribeToResourceManager()
        {
            if (resourceManager == null)
            {
                TryGetResourceManagerFromGameManager();
            }

            resourceManager?.Subscribe(this);
        }

        private void UnsubscribeFromResourceManager()
        {
            resourceManager?.Unsubscribe(this);
        }

        private void TryGetResourceManagerFromGameManager()
        {
            var gameManager = Core.GameManager.Instance;
            if (gameManager != null)
            {
                resourceManager = gameManager.ResourceManager;
            }
        }

        private void RefreshDisplay()
        {
            if (resourceManager == null)
            {
                return;
            }

            UpdateResourceDisplay(ResourceType.Spice, resourceManager.GetResource(ResourceType.Spice));
            UpdateResourceDisplay(ResourceType.Power, resourceManager.GetResource(ResourceType.Power));
        }

        private void UpdateResourceDisplay(ResourceType resourceType, int value)
        {
            switch (resourceType)
            {
                case ResourceType.Spice:
                    UpdateSpiceDisplay(value);
                    break;
                case ResourceType.Power:
                    UpdatePowerDisplay(value);
                    break;
            }
        }

        private void UpdateSpiceDisplay(int value)
        {
            if (spiceText != null)
            {
                spiceText.text = string.Format(spiceFormat, value);
            }
        }

        private void UpdatePowerDisplay(int value)
        {
            if (powerText != null)
            {
                powerText.text = string.Format(powerFormat, value);
            }
        }
    }
}
