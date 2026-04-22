using ClumsyWizard.Core;
using System;
using System.Collections;
using UnityEngine;

public class InputManager : CW_Persistant<InputManager>, ISceneLoadEvent
{
    public Action OnPause;
    public Action OnBackSpace;
    public Action OnContinueDialogue;
    public Action<char> GetLetter;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CW_HUDMenuManager.Instance.IsAnyMenuOpen)
                CW_HUDMenuManager.Instance.CloseLastMenu();
            else
                OnPause?.Invoke();
        }

        if(Input.GetKeyDown(KeyCode.Backspace))
            OnBackSpace?.Invoke();

        if(Input.anyKey && Input.inputString.Length != 0 && char.IsLetter(Input.inputString[0]))
            GetLetter(char.ToLower(Input.inputString[0]));

        if(Input.GetKeyDown(KeyCode.Space))
            OnContinueDialogue?.Invoke();
    }

    //Clean up
    public void OnSceneLoadOver(Action onComplete)
    {
        onComplete?.Invoke();
    }

    public void OnSceneLoadTriggered(Action onComplete)
    {
        onComplete?.Invoke();
    }
}