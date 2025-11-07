using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public enum RaceState
{
    Preparation,
    CoundDown,
    Race,
    Passed
}
public class RaceStateTracker : MonoBehaviour, IDependency<TrackpointCircuit>
{
    public event UnityAction PeparationStarted;
    public event UnityAction Started;
    public event UnityAction Completed;
    public event UnityAction <TrackPoint> TrackPointPassed;
    public event UnityAction<int> LapCompleted;

    private TrackpointCircuit trackPointCircuit;
    public void Construct(TrackpointCircuit trackpointCircuit) => this.trackPointCircuit = trackpointCircuit;

    [SerializeField] private Timer countdownTimer;
    [SerializeField] private int lapsToCompleted;

    public Timer countDownTimer => countdownTimer;

    private RaceState state;
    public RaceState State => state;

    private void StartState(RaceState state)
    {
        this.state = state;
    }
   

    private void Start()
    {
        StartState(RaceState.Preparation);

        countdownTimer.enabled = false;

        countdownTimer.Finished += OnCountdownTimerFinished;

        trackPointCircuit.TrackPointTriggered += OnTrackPointTriddered;
        trackPointCircuit.LapCompleted += OnLapCompleted;
    }

    

    private void OnDestroy()
    {
        countdownTimer.Finished -= OnCountdownTimerFinished;

        trackPointCircuit.TrackPointTriggered -= OnTrackPointTriddered;
        trackPointCircuit.LapCompleted -= OnLapCompleted;
    }

    private void OnTrackPointTriddered(TrackPoint trackPoint)
    {
        TrackPointPassed?.Invoke(trackPoint);
    }
    private void OnCountdownTimerFinished()
    {
        StartRace();
    }


    private void OnLapCompleted(int lapAmount)
    {
        if(trackPointCircuit.Type == TrackType.Sprint)
        {
            CompletedRace();
        }

        if (trackPointCircuit.Type == TrackType.Circular)
        {
            if (lapAmount == lapsToCompleted)
                CompletedRace();
            else
                CompleteLap(lapAmount);
        }
    }

    public void LauchPeparationStart()
    {
        if (state != RaceState.Preparation) return;
        StartState(RaceState.CoundDown);

        countdownTimer.enabled = true;
        PeparationStarted?.Invoke();
    }

    public void StartRace()
    {
        if (state != RaceState.CoundDown) return;
        StartState(RaceState.Race);

        Started?.Invoke();
    }

    public void CompletedRace()
    {
        if (state != RaceState.Race) return;
        StartState(RaceState.Passed);

        Completed?.Invoke();
    }

    public void CompleteLap(int lapAmount)
    {
        LapCompleted?.Invoke(lapAmount);
    }

 
}
