using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ServiceLocator.Events
{
    public class EventService
    {
        public EventController  OnEnterButtonClicked { get; private set; }
        public EventController OnExitButtonClicked { get; private set; }
        public EventController OnTogglePanelButtonClicked { get; private set; }
        public EventController OnProceedButtonClicked { get; private set; }
        //public EventController OnBlueButtonClicked { get; private set; }
        // public EventController OnBackButtonClicked { get; private set; }
        public EventService()
        {
            OnEnterButtonClicked = new EventController();
            OnExitButtonClicked = new EventController();
            OnTogglePanelButtonClicked = new EventController();
            OnProceedButtonClicked = new EventController();
            //OnBlueButtonClicked = new EventController();
            //OnBackButtonClicked = new EventController();

        }

    }
}