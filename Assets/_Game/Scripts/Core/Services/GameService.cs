using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Services
{
    /// <summary>
    /// A simple Service Locator.
    /// Registers and retrieves services by their Type.
    /// </summary>
    public static class GameService
    {
        private static readonly Dictionary<Type, IService> _services = new Dictionary<Type, IService>();

        /// <summary>
        /// Register a service instance.
        /// </summary>
        public static void Register<T>(T service) where T : IService
        {
            var type = typeof(T);
            if (_services.ContainsKey(type))
            {
                Debug.LogWarning($"Service {type.Name} is already registered. Overwriting.");
                _services[type] = service;
            }
            else
            {
                _services.Add(type, service);
            }
        }

        /// <summary>
        /// Get a service instance.
        /// </summary>
        public static T Get<T>() where T : IService
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var service))
            {
                return (T)service;
            }
            
            Debug.LogError($"Service {type.Name} not found! Make sure to Register it first.");
            return default;
        }

        /// <summary>
        /// Clears all services. Call this on Game Shutdown.
        /// </summary>
        public static void Clear()
        {
            _services.Clear();
        }
    }
}