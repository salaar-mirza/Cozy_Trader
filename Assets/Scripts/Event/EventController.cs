using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocator.Events
{
    // ------------------ Action (no params) ------------------
    public class EventController
    {
        private event Action baseEvent;

        public void InvokeEvent() => baseEvent?.Invoke();
        public void AddListener(Action listner) => baseEvent += listner;
        public void RemoveListener(Action listner) => baseEvent -= listner;




    }

    // ------------------ Action<T> ------------------
    public class EventController<T>
    {
        public event Action<T> baseEvent;

        public void InvkeEvent(T type) => baseEvent?.Invoke(type);
        public void AddListener(Action<T> listner) => baseEvent += listner;
        public void RemoveListener(Action<T> listner) => baseEvent -= listner;


    }
}