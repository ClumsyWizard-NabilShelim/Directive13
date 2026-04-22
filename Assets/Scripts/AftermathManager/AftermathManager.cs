using UnityEngine;
using System.Collections.Generic;
using TMPro;
using ClumsyWizard.UI;
using ClumsyWizard.Utilities;
using ClumsyWizard.Audio;

public class AftermathManager : MonoBehaviour
{
    [SerializeField] private CW_AudioPlayer audioPlayer;

    [SerializeField] private List<AftermathSO> aftermaths;
    [SerializeField] private Animator animator;
    [SerializeField] private CW_Button closeButton;

    [Header("Stranger")]
    [SerializeField] private Animator strangerAnimator;
    [SerializeField] private CW_Dictionary<int, ConversationDataSO> conversations;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI newsWarEffortText;
    [SerializeField] private TextMeshProUGUI internalReportWarEffortText;
    [SerializeField] private TextMeshProUGUI internalReportInsurgencyText;

    private void Start()
    {
        ShowAfterMath(aftermaths[PlayerDataManager.Instance.Day]);

        closeButton.SetClickEvent(Close);
    }

    private void ShowAfterMath(AftermathSO so)
    {
        DayOutCome outcome = PlayerDataManager.Instance.GetOutCome();

        newsWarEffortText.text = "";
        internalReportWarEffortText.text = "";
        internalReportInsurgencyText.text = "";

        if(outcome.CodeSent)
        {
            newsWarEffortText.text = so.CodeSentOutcomeNews == "" ? GetRandomPropaganda() : so.CodeSentOutcomeNews;
            internalReportWarEffortText.text = so.CodeSentOutcomeInternal;
        }
        else
        {
            newsWarEffortText.text = GetRandomPropaganda();    
            internalReportWarEffortText.text = so.CodeDiscardOutcomeInternal;
        }

        if(outcome.CorrectVerdict)
        {
            internalReportInsurgencyText.text = so.RecordingCorrectlyJudgedOutcomeInternal;
        }
        else
        {
            internalReportInsurgencyText.text = so.RecordingIncorrectlyJudgedOutcomeInternal;
        }

        audioPlayer.Play("Slide");
        animator.SetBool("MoveIn", true);
    }

    private string GetRandomPropaganda()
    {
        int rand = Random.Range(0, 2);
        if(rand == 0)
            return "Another successful day on the front lines for our brave soldiers, who continue to secure peace and stability.";
        else if(rand == 1)
            return "Our nation continues to advance against hostile forces, bringing victory closer while securing freedom for both our people and those oppressed beyond our borders.";
        else
            return "Another decisive victory in enemy territory marks steady progress toward the war’s end, with triumph now firmly within reach.";         
    }

    private void Close()
    {
        audioPlayer.Play("Slide");
        animator.SetBool("MoveIn", false);
        if(conversations.ContainsKey(PlayerDataManager.Instance.Day))
        {
            audioPlayer.Play("Slide");
            strangerAnimator.SetBool("Show", true);
            DialogueManager.Instance.ShowDialogue(conversations[PlayerDataManager.Instance.Day], () => 
            {
                audioPlayer.Play("Slide");
                strangerAnimator.SetBool("Show", false);
                PlayerDataManager.Instance.NextDay();
            });
        }
        else
        {
            PlayerDataManager.Instance.NextDay();
        }
    }
}