using UnityEngine;
using TMPro;
using System.Collections.Generic;
using ClumsyWizard.Core;
using ClumsyWizard.Utilities;
using System;
using ClumsyWizard.Audio;

[Flags]
public enum DecryptionType
{
    Cipher = 2,
    A1Z26 = 4
}

[Serializable]
public class CodeData
{
    public string EncryptedCode;
    public string DecryptedCode;
    public int Shift;
    public DecryptionType Type;
}

public class CodeManager : CW_Singleton<CodeManager>
{
    [SerializeField] private CW_AudioPlayer audioPlayer;

    [SerializeField] private Animator clipboardAnimator;
    [SerializeField] private StampArea[] stampAreas;

    [SerializeField] private List<CodeData> codes;
    private CodeData currentCode;
    private string decodedCode;

    [Header("Letters")]
    [SerializeField] private CW_Dictionary<char, Sprite> letters;

    [Header("UI")]   
    [SerializeField] private TextMeshProUGUI encryptedCode;
    [SerializeField] private Transform letterBoxHolder;
    [SerializeField] private LetterBox letterBoxPrefab;
    private List<LetterBox> letterboxes = new List<LetterBox>();
    private int currentLetterIndex;

    private bool setupComplete;

    public void Initialize()
    {
        InputManager.Instance.OnBackSpace += LetterErased;    
        InputManager.Instance.GetLetter += LetterEntered;

        for(int i = 0; i <stampAreas.Length; i++)
        {
            stampAreas[i].OnStamped += Stamped;
        }

        for (int i = 0; i < codes.Count; i++)
        {
            codes[i].EncryptedCode = codes[i].EncryptedCode.ToLower();
            codes[i].DecryptedCode = codes[i].DecryptedCode.ToLower();
        }
    }

    public void ShowCode()
    {
        currentCode = codes[PlayerDataManager.Instance.Day];

        encryptedCode.text = currentCode.EncryptedCode + (currentCode.Type.HasFlag(DecryptionType.Cipher) ? $"\n(Shift backwards by: {currentCode.Shift})" : "");
        CreateLetterBoxes();

        audioPlayer.Play("Slide");
        clipboardAnimator.SetBool("MoveIn", true);

        for(int i = 0; i <stampAreas.Length; i++)
        {
            stampAreas[i].SetCanBeStamped(false);
        }
    }

    private void CreateLetterBoxes()
    {
        decodedCode = "";
        letterboxes = new List<LetterBox>();
        for (int i = 0; i < currentCode.DecryptedCode.Length; i++)
        {
            LetterBox letterBox = Instantiate(letterBoxPrefab, letterBoxHolder);
            letterBox.Initialize(char.IsWhiteSpace(currentCode.DecryptedCode[i]));

            if(char.IsWhiteSpace(currentCode.DecryptedCode[i]))
                continue;

            letterboxes.Add(letterBox);
        }

        setupComplete = true;
        currentLetterIndex = 0;
    }

    public void LetterEntered(char letter)
    {
        if(!setupComplete)
            return;

        audioPlayer.Play("Type");
        decodedCode += letter;
        letterboxes[currentLetterIndex].SetLetter(letters[letter]);
        currentLetterIndex++;
        if(currentLetterIndex >= letterboxes.Count)
        {
            currentLetterIndex = letterboxes.Count - 1;
            CheckCodeBroken();
            return;
        }
    }
    
    private void LetterErased()
    {
        if(!setupComplete)
            return;

        audioPlayer.Play("Type");
        if(!letterboxes[currentLetterIndex].HasLetter)
        {
            letterboxes[currentLetterIndex].SetLetter(null);
            currentLetterIndex--;
            if(currentLetterIndex < 0)
                currentLetterIndex = 0;

            if(letterboxes[currentLetterIndex].HasLetter)
                LetterErased();
                
            return;
        }

        letterboxes[currentLetterIndex].SetLetter(null);
        decodedCode = decodedCode.Substring(0, currentLetterIndex);
    }
    private void CheckCodeBroken()
    {
        if(decodedCode == currentCode.DecryptedCode.Replace(" ", ""))
        {
            audioPlayer.Play("Correct");
            for(int i = 0; i <stampAreas.Length; i++)
            {
                stampAreas[i].SetCanBeStamped(true);
            }
        }
        else
        {
            audioPlayer.Play("Wrong");
            print("wrong");
        }
    }

    public void Stamped(StampType stampType)
    {
        if(stampType == StampType.Accept || stampType == StampType.Reject)
        {
            GameManager.Instance.CodeBroken(stampType);
            audioPlayer.Play("Slide");
            clipboardAnimator.SetBool("MoveIn", false);
        }
        else
        {
            print("Invalid stamp type: " + stampType);
        }
    }

    //Clean up
    private void OnDestroy()
    {
        InputManager.Instance.OnBackSpace -= LetterErased;  
        InputManager.Instance.GetLetter -= LetterEntered;  
    }
}