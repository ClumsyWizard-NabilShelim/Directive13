using UnityEngine;
using ClumsyWizard.Utilities;
using UnityEngine.UI;
using ClumsyWizard.Core;

public class EndingManager : MonoBehaviour
{
    [SerializeField] private CW_Dictionary<EndGameVerdict, ConversationDataSO> dialgoues;
    [SerializeField] private CW_Dictionary<EndGameVerdict, Sprite> verdictImage;

    [SerializeField] private Image verdict;

    private void Start()
    {
        verdict.sprite = verdictImage[PlayerDataManager.Instance.Verdict];

        DialogueManager.Instance.ShowDialogue(dialgoues[PlayerDataManager.Instance.Verdict], () => 
        {
            CW_SceneManagement.Instance.Load("EndingQuote");
        });
    }
}