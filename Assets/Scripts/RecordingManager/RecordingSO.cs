using UnityEngine;
using System;
using System.Collections.Generic;

public enum SpeakerType
{
    Speaker_1,
    Speaker_2
}

[Serializable]
public class SpeakerDialogueData
{
    public SpeakerType Speaker;
    public string Dialogue;
}

[CreateAssetMenu(fileName = "New Recording SO", menuName = "Recording/Dialogue")]
public class RecordingSO : ScriptableObject 
{

    [field: SerializeField] public List<SpeakerDialogueData> Recording {get; private set;}
    [field: SerializeField] public List<RecordingSpeakerSO> Speakers {get; private set;}
    [field: SerializeField] public StampType CorrectVerdict {get; private set;}
}