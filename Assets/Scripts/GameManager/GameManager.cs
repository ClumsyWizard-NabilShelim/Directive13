using UnityEngine;
using ClumsyWizard.Core;
using TMPro;

public enum GameState
{
    DayStart,
    BreakingCode,
    Recording,
    DayOver
}

public class GameManager : CW_Singleton<GameManager>
{
    public GameState State { get; private set; }
    [SerializeField] private TextMeshProUGUI dayText;
    [SerializeField] private Animator animator;

    private void Start() 
    {
        CodeManager.Instance.Initialize();
        RecordingManager.Instance.Initialize();
        SetState(GameState.DayStart);
    }

    private void SetState(GameState state)
    {
        if(State == state && state != GameState.DayStart)
            return;

        State = state;

        switch (State)
        {
            case GameState.DayStart:
                DayStart();
                break;
            case GameState.BreakingCode:
                BreakingCode();
                break;
            case GameState.Recording:
                Recording();
                break;
            case GameState.DayOver:
                DayOver();
                break;
            default:
                break;
        }
    }

    //Day start
    private void DayStart()
    {
        dayText.text = "DAY " + (PlayerDataManager.Instance.Day + 1).ToString();
        Invoke("ChangeToBreakingCode", 2.0f);
    }

    private void ChangeToBreakingCode()
    {
        SetState(GameState.BreakingCode);
    }

    //Breaking code
    private void BreakingCode()
    {
        CodeManager.Instance.ShowCode();
    }

    public void CodeBroken(StampType stampType)
    {
        if(stampType == StampType.Accept)
        {
            PlayerDataManager.Instance.SetTodayCodeSentOutcome(true);
            PlayerDataManager.Instance.IncreaseStat(PlayerStat.WarEffort, PlayerDataManager.Instance.Day == PlayerDataManager.MAX_DAY ? 10 : 2);
        }
        else if(stampType == StampType.Reject)
        {
            PlayerDataManager.Instance.SetTodayCodeSentOutcome(false);
            PlayerDataManager.Instance.DecreaseStat(PlayerStat.WarEffort, PlayerDataManager.Instance.Day == PlayerDataManager.MAX_DAY ? 10 : 2);
        }

        Invoke("ChangeToRecording", 1.0f);
    }

    private void ChangeToRecording()
    {
        SetState(GameState.Recording);
    }

    //Recording
    private void Recording()
    {
        RecordingManager.Instance.ShowRecording();
    }

    public void RecordingSolved(bool isCorrect)
    {
        print(isCorrect);
        if(isCorrect)
        {
            PlayerDataManager.Instance.SetTodayJudgementOutcome(true);
            PlayerDataManager.Instance.IncreaseStat(PlayerStat.GovermentStanding, PlayerDataManager.Instance.Day == PlayerDataManager.MAX_DAY ? 5 : 2);
        }
        else
        {
            PlayerDataManager.Instance.SetTodayJudgementOutcome(false);
            PlayerDataManager.Instance.IncreaseStat(PlayerStat.Insurgency, PlayerDataManager.Instance.Day == PlayerDataManager.MAX_DAY ? 10 : 3);
            PlayerDataManager.Instance.DecreaseStat(PlayerStat.GovermentStanding, PlayerDataManager.Instance.Day == PlayerDataManager.MAX_DAY ? 10 : 2);
        }

        Invoke("ChangeToDayOver", 1.0f);
    }

    private void ChangeToDayOver()
    {
        SetState(GameState.DayOver);
    }

    //Day Over
    private void DayOver()
    {
        dayText.text = "End of Day";
        animator.SetTrigger("FadeIn");
        Invoke("DelayedLevelLoad", 1.5f);
    }

    private void DelayedLevelLoad()
    {
        CW_SceneManagement.Instance.Load("AfterMathArea");
    }
}