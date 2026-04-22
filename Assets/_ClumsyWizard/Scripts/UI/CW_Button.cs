using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using ClumsyWizard.Audio;

namespace ClumsyWizard.UI
{
    public class CW_Button : MonoBehaviour, IPointerUpHandler, IPointerDownHandler
    {
        private Action onClick;
        private CW_AudioPlayer audioPlayer;

        private void Start()
        {
            audioPlayer = GetComponent<CW_AudioPlayer>();    
        }

        public void AddClickEvent(Action clickEvent)
        {
            onClick += clickEvent;
        }
        public void SetClickEvent(Action clickEvent)
        {
            onClick = clickEvent;
        }
        public void RemoveClickEvent(Action clickEvent)
        {
            onClick -= clickEvent;
        }
        public void ResetClickEvent()
        {
            onClick = null;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            audioPlayer.Play("Click");
            onClick?.Invoke();
        }
    }
}
