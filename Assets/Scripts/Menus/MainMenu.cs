using UnityEngine;
using ClumsyWizard.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private CW_Button playButton;

    private void Start()
    {
        playButton.SetClickEvent(() =>
        {
            PlayerDataManager.Instance.ResetData();
        });    
    }
}