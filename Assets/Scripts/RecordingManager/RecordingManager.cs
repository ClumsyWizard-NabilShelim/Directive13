using UnityEngine;
using ClumsyWizard.Core;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using ClumsyWizard.Audio;

public class RecordingManager : CW_Singleton<RecordingManager>
{
    [SerializeField] private CW_AudioPlayer audioPlayer;

    [SerializeField] private List<RecordingSO> recordings;
    [SerializeField] private PersonalInfoClipBoard clipBoard;
    [SerializeField] private GameObject infoTextHolder;
    private RecordingSO currentRecording;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI recordingText;

    public void Initialize()
    {
        infoTextHolder.SetActive(true);
        clipBoard.OnStamped += OnStamped;
    }

    public void ShowRecording()
    {
        audioPlayer.Play("Slide");
        infoTextHolder.SetActive(false);
        currentRecording = recordings[PlayerDataManager.Instance.Day];

        clipBoard.Show(currentRecording.Speakers);

        recordingText.text = "";
        string conversationText = "";
        for (int i = 0; i < currentRecording.Recording.Count; i++)
        {
            conversationText += currentRecording.Speakers[(int)currentRecording.Recording[i].Speaker].Name + ": " + currentRecording.Recording[i].Dialogue + "\n\n";
        }

        StartCoroutine(RollOutText(conversationText));
    }

    private IEnumerator RollOutText(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            audioPlayer.Play("Type");
            recordingText.text += text[i];
            yield return new WaitForSeconds(0.02f);
        }
    }

    private void OnStamped(StampType stampType)
    {
        GameManager.Instance.RecordingSolved((int)(currentRecording.CorrectVerdict) == -1 || stampType == currentRecording.CorrectVerdict);
        audioPlayer.Play("Slide");
        clipBoard.MoveOut(); 
    }
}