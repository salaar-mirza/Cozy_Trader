using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocator.Events
{
    public class EventService
    {
        public EventController  OnRedButtonClicked { get; private set; }
        public EventController OnGreenButtonClicked { get; private set; }
        public EventController OnBlueButtonClicked { get; private set; }
        public EventController OnBackButtonClicked { get; private set; }
        public EventService()
        {
            OnRedButtonClicked = new EventController();
            OnGreenButtonClicked = new EventController();
            OnBlueButtonClicked = new EventController();
            OnBackButtonClicked = new EventController();

        }

    }
}