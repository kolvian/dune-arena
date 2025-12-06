using System.Collections.Generic;
using DuneArena.Core;

namespace DuneArena.Resources
{
    /// <summary>
    /// Manages game resources using the Observer pattern.
    /// Acts as the Subject that notifies observers of resource changes.
    /// </summary>
    public class ResourceManager : IResourceManager, IGameService
    {
        private const int InitialSpice = 100;
        private const int InitialPower = 0;

        private readonly Dictionary<ResourceType, int> resources;
        private readonly List<IResourceObserver> observers;

        public ResourceManager()
        {
            resources = new Dictionary<ResourceType, int>
            {
                { ResourceType.Spice, InitialSpice },
                { ResourceType.Power, InitialPower }
            };
            observers = new List<IResourceObserver>();
        }

        public void Initialize()
        {
            NotifyAllResourceValues();
        }

        public void Shutdown()
        {
            observers.Clear();
        }

        public int GetResource(ResourceType resourceType)
        {
            return resources.TryGetValue(resourceType, out int value) ? value : 0;
        }

        public void AddResource(ResourceType resourceType, int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            int oldValue = GetResource(resourceType);
            resources[resourceType] = oldValue + amount;
            int newValue = resources[resourceType];

            NotifyObservers(resourceType, oldValue, newValue);
        }

        public bool SpendResource(ResourceType resourceType, int amount)
        {
            if (!HasEnoughResource(resourceType, amount))
            {
                return false;
            }

            int oldValue = GetResource(resourceType);
            resources[resourceType] = oldValue - amount;
            int newValue = resources[resourceType];

            NotifyObservers(resourceType, oldValue, newValue);
            return true;
        }

        public bool HasEnoughResource(ResourceType resourceType, int amount)
        {
            return GetResource(resourceType) >= amount;
        }

        public void Subscribe(IResourceObserver observer)
        {
            if (observer != null && !observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void Unsubscribe(IResourceObserver observer)
        {
            observers.Remove(observer);
        }

        private void NotifyObservers(ResourceType resourceType, int oldValue, int newValue)
        {
            foreach (IResourceObserver observer in observers)
            {
                observer.OnResourceChanged(resourceType, oldValue, newValue);
            }
        }

        private void NotifyAllResourceValues()
        {
            foreach (var kvp in resources)
            {
                NotifyObservers(kvp.Key, kvp.Value, kvp.Value);
            }
        }
    }
}
