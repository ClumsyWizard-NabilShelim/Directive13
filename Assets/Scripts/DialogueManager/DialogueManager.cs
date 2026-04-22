using UnityEngine;
using ClumsyWizard.Core;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using ClumsyWizard.UI;
using System;
using ClumsyWizard.Audio;

public class DialogueManager : CW_Singleton<DialogueManager>
{
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private CW_Button continueButton;
    [SerializeField] private CW_AudioPlayer audioPlayer;
    private Action onDialogueOver;

    private ConversationDataSO currentConversation;
    private Queue<DialogueData> dialogues;
    private string currentDialogue;
    private string currentName;

    private bool showingDialogue;
    private bool rollingText;

    protected override void Awake()
    {
        base.Awake();

        continueButton.gameObject.SetActive(false);
        dialogueText.text = "";
    }

    private void Start()
    {
        InputManager.Instance.OnContinueDialogue += NextDialogue;
        continueButton.SetClickEvent(NextDialogue);
    }

    public void ShowDialogue(ConversationDataSO conversation, Action onDialogueOver)
    {
        showingDialogue = true;
        this.onDialogueOver = onDialogueOver;
        currentConversation = conversation;

        dialogues = new Queue<DialogueData>();
        for (int i = 0; i < currentConversation.Dialogues.Count; i++)
        {
            dialogues.Enqueue(currentConversation.Dialogues[i]);
        }

        continueButton.gameObject.SetActive(true);
        NextDialogue();
    }

    private void NextDialogue()
    {
        if(!showingDialogue)
            return;

        if(rollingText)
        {
            StopAllCoroutines();
            dialogueText.text = currentName + currentDialogue;
            rollingText = false;
            return;
        }

        dialogueText.text = "";

        if(dialogues.Count == 0)
        {
            showingDialogue = false;
            onDialogueOver?.Invoke();
            continueButton.gameObject.SetActive(false);
            return;
        }

        DialogueData so = dialogues.Dequeue();
        currentName = "<color=#34AFC8>" + so.Speaker.Name + ": </color>";
        currentDialogue = so.Dialogue;
        StartCoroutine(RollOutDialogue(currentName, currentDialogue));
    }

    private IEnumerator RollOutDialogue(string speakerName, string dialogue)
    {
        rollingText = true;

        dialogueText.text = speakerName;
        for (int i = 0; i < dialogue.Length; i++)
        {
            audioPlayer.Play("Type");
            dialogueText.text += dialogue[i];
            yield return new WaitForSeconds(0.01f);
        }

        rollingText = false;
    }

    //Cleanup
    private void OnDestroy()
    {
        InputManager.Instance.OnContinueDialogue -= NextDialogue;
    }
}
