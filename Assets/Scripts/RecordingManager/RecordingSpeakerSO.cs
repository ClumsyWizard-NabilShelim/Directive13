using UnityEngine;
using System.Collections.Generic;

public enum Sex
{
    Unknown = -1,
    Male,
    Female
}

[CreateAssetMenu(fileName = "New Recording Speaker SO", menuName = "Recording/Speaker")]
public class RecordingSpeakerSO : ScriptableObject
{
    [field: SerializeField] public string Name {get; private set;}
    [field: SerializeField] public int Age {get; private set;}
    [field: SerializeField] public Sex Sex {get; private set;}
    [field: SerializeField] public string Occupation {get; private set;}
    [field: SerializeField] public List<string> Notes {get; private set;}
}