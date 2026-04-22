using UnityEngine;
using ClumsyWizard.Core;
using ClumsyWizard.Utilities;
using System;
using System.Collections.Generic;

public enum PlayerStat
{
    GovermentStanding,
    WarEffort,
    Insurgency
}

public enum EndGameVerdict
{
    None = -1,
    CapturedForInterigation, //Government standing 0
    ExecutedForTreason, //War effor 0
    LandGrantOnBloodLand, //Against rebels
    OnTrial// With rebels
}

public class DayOutCome
{
    public bool CodeSent;
    public bool CorrectVerdict;
}

public class PlayerDataManager : CW_Persistant<PlayerDataManager>, ISceneLoadEvent
{
    public static int MIN_DAY = 0;
    public static int MAX_DAY = 12;

    public int Day {get; private set;} = 0;
    public CW_Dictionary<PlayerStat, int> Standing { get; private set; }
    private List<DayOutCome> outcomes;

    public EndGameVerdict Verdict {get; private set;}

    private void Start()
    {
        ResetData();
    }

    public void IncreaseStat(PlayerStat stat, int amount)
    {
        Standing[stat] += amount;
    }

    public void DecreaseStat(PlayerStat stat, int amount)
    {
        Standing[stat] -= amount;
    }

    public void NextDay()
    {
        Day++;
        if(Day > MAX_DAY)
        {
            CheckFinalStanding();
            CW_SceneManagement.Instance.Load("Ending");
        }
        else
        {
            if(CheckStanding())
            {
                CW_SceneManagement.Instance.Load("Ending");
                return;
            }
            CW_SceneManagement.Instance.Load("WorkingArea");
        }
    }

    public void ResetData()
    {
        Verdict = EndGameVerdict.None;
        Day = MIN_DAY;

        outcomes = new List<DayOutCome>();
        for (int i = 0; i <= MAX_DAY; i++)
        {
            outcomes.Add(new DayOutCome());
        }
        Standing = new CW_Dictionary<PlayerStat, int>();
        Standing.Add(PlayerStat.GovermentStanding, 10);
        Standing.Add(PlayerStat.WarEffort, 5);
        Standing.Add(PlayerStat.Insurgency, 0);
    }

    private bool CheckStanding()
    {
        if(Standing[PlayerStat.WarEffort] <= 0)
        {
            Verdict = EndGameVerdict.ExecutedForTreason;
            return true;
        }
        else if(Standing[PlayerStat.GovermentStanding] <= 0)
        {
            Verdict = EndGameVerdict.CapturedForInterigation;
            return true;
        }

        return false;
    }

    private void CheckFinalStanding()
    {
        if(Standing[PlayerStat.WarEffort] < Standing[PlayerStat.Insurgency] && Standing[PlayerStat.GovermentStanding] < Standing[PlayerStat.Insurgency])
        {
            Verdict = EndGameVerdict.OnTrial;
        }
        else
        {
            Verdict = EndGameVerdict.LandGrantOnBloodLand;
        }
    }

    public DayOutCome GetOutCome()
    {
        return outcomes[Day];
    }

    public void SetTodayCodeSentOutcome(bool outcome)
    {
        outcomes[Day].CodeSent = outcome;
    }

    public void SetTodayJudgementOutcome(bool outcome)
    {
        outcomes[Day].CorrectVerdict = outcome;
    }

    //Clean up
    public void OnSceneLoadOver(Action onComplete)
    {
        onComplete?.Invoke();
    }

    public void OnSceneLoadTriggered(Action onComplete)
    {
        onComplete?.Invoke();
    }
}
