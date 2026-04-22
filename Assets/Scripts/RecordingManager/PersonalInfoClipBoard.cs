using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

[Serializable]
public class InfoUIElements
{
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI AgeText;
    public TextMeshProUGUI SexText;
    public TextMeshProUGUI OccupationText;
    public TextMeshProUGUI NoteText;
}

public class PersonalInfoClipBoard : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private StampArea[] stampAreas;
    public Action<StampType> OnStamped;

    [Header("UI")]
    [SerializeField] private List<InfoUIElements> uiElements;

    private void Start()
    {
        animator = GetComponent<Animator>();    
    }

    public void Show(List<RecordingSpeakerSO> speakers)
    {
        for (int i = 0; i < uiElements.Count; i++)
        {
            uiElements[i].NameText.text = speakers[i].Name;
            uiElements[i].AgeText.text = speakers[i].Age < 0 ? "UnKnown" : speakers[i].Age.ToString();
            uiElements[i].SexText.text = speakers[i].Sex.ToString();
            uiElements[i].OccupationText.text = speakers[i].Occupation;

            uiElements[i].NoteText.text = "";
            for (int j = 0; j < speakers[i].Notes.Count; j++)
            {
                uiElements[i].NoteText.text += "- " + speakers[i].Notes[j] + "\n";
            }
        }

        animator.SetBool("MoveIn", true);

        for(int i = 0; i <stampAreas.Length; i++)
        {
            stampAreas[i].SetCanBeStamped(true);
            stampAreas[i].OnStamped += OnStamped;
        }
    }

    public void MoveOut()
    {
        animator.SetBool("MoveIn", false);
    }
}