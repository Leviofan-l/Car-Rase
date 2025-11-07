using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIRaceRecordTimePanel : MonoBehaviour, IDependency<RaceRecordTime>, IDependency<RaceStateTracker>
{
    [SerializeField] private GameObject resultRecordObject;
    [SerializeField] private GameObject currentRecordObject;
    [SerializeField] private Text resultRecordTime;
    [SerializeField] private Text currentRecordTime;

    [SerializeField] private Text recordLable;


    private RaceRecordTime raceRecordTime;
    public void Construct(RaceRecordTime obj) => raceRecordTime = obj;
    private RaceStateTracker raceStateTracker;
    public void Construct(RaceStateTracker obj) => raceStateTracker = obj;


    private void Start()
    {
        raceStateTracker.Started += OnRaceStart;
        raceStateTracker.Completed += OnRaceCompleted;

        resultRecordObject.SetActive(true);
        currentRecordObject.SetActive(true);
    }

    private void OnDestroy()
    {
        raceStateTracker.Started += OnRaceStart;
        raceStateTracker.Completed += OnRaceCompleted;
    }
    private void OnRaceStart()
    {
        if (raceRecordTime.PlayerRecordTime > raceRecordTime.RecordTime || raceRecordTime.RecordWasSet == false)
        {
            resultRecordObject.SetActive(true);
            resultRecordTime.text = StringTime.SecondToTimeString(raceRecordTime.RecordTime);
        }

        if (raceRecordTime.RecordWasSet == true)
        {
            currentRecordObject.SetActive(true);
            currentRecordTime.text = StringTime.SecondToTimeString(raceRecordTime.PlayerRecordTime);
        }
    }
    private void OnRaceCompleted()
    {
        resultRecordObject.SetActive(true);
        currentRecordObject.SetActive(true);
    }


}
