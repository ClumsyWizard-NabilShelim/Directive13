using UnityEngine;

[CreateAssetMenu(fileName = "AftermathSO", menuName = "Aftermath")]
public class AftermathSO : ScriptableObject
{
    [field: Header("Code")]
    [field: SerializeField, TextArea(3, 3)] public string CodeSentOutcomeNews {get; private set;}
    [field: SerializeField, TextArea(3, 3)] public string CodeSentOutcomeInternal {get; private set;}
    [field: SerializeField, TextArea(3, 3)] public string CodeDiscardOutcomeInternal {get; private set;}

    [field: Header("Recording")]
    [field: SerializeField, TextArea(3, 3)] public string RecordingCorrectlyJudgedOutcomeInternal {get; private set;}
    [field: SerializeField, TextArea(3, 3)] public string RecordingIncorrectlyJudgedOutcomeInternal {get; private set;}
}