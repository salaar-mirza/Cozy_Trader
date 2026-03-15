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
        // --- Private Fields ---
        private static readonly HashSet<Action<T>> _bindings = new HashSet<Action<T>>();

        // --- Public Methods ---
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
}