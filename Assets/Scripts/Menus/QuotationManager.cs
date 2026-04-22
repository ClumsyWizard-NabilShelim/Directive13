using UnityEngine;
using ClumsyWizard.Core;

public class QuotationManager : MonoBehaviour
{
    [SerializeField] private string targetLevel;
    [SerializeField] private float delay;

    private void Start()
    {
        Invoke("Load", delay); 
    }

    private void Load()
    {
        CW_SceneManagement.Instance.Load(targetLevel);
    }
}