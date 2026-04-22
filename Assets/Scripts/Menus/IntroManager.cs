using UnityEngine;
using ClumsyWizard.Core;

public class IntroManager : MonoBehaviour
{
    [SerializeField] private ConversationDataSO conversation;

    private void Start()
    {
        DialogueManager.Instance.ShowDialogue(conversation, () => 
        {
            CW_SceneManagement.Instance.Load("WorkingArea");
        });  
    }
}