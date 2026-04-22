using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class DialogueData
{
    public RecordingSpeakerSO Speaker;
    [TextArea(5, 10)] public string Dialogue;
}

[CreateAssetMenu(menuName = "Story/Dialogue Cointainer")]
public class ConversationDataSO : ScriptableObject
{
    [field: SerializeField] public List<DialogueData> Dialogues { get; private set; }
}