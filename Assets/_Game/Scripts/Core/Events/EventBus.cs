using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.Events
{
    /// <summary>
    /// A simple, type-safe Event Bus.
    /// Systems subscribe to specific Event Structs (T).
    /// </summary>
    public static class EventBus<T> where T : IGameEvent
    {
        private static readonly HashSet<Action<T>> _bindings = new HashSet<Action<T>>();

        public static void Subscribe(Action<T> binding)
        {
            _bindings.Add(binding);
        }

        public static void Unsubscribe(Action<T> binding)
        {
            _bindings.Remove(binding);
        }

        public static void Publish(T eventData)
        {
            foreach (var binding in _bindings)
            {
                binding.Invoke(eventData);
            }
        }

        public static void Clear()
        {
            _bindings.Clear();
        }
    }

    // Helper class to clear all buses (useful for scene transitions or game reset)
    public static class EventBusUtil
    {
        public static void ClearAll()
        {
            // In a more complex reflection-based system, we would clear all generic types.
            // For now, we rely on individual systems to Unsubscribe in OnDisable/Dispose.
            // This is a placeholder for future cleanup logic if needed.
        }
    }
}