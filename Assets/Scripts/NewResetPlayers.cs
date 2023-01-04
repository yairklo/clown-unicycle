using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class NewResetPlayers : MonoBehaviour
{
    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;

    private Vector3 _checkPoint = Vector3.zero;
    private GameObject _players;
    private NewKiller _killer;
    public CinemachineVirtualCamera cameraFollower;
    private const int ClownIndex = 0;
    private const int WheelIndex = 1;
    //[SerializeField] private BirdManager _birdManager;
    
    void Start()
    {
        Reset();
    }

    public void SetCheckPoint(Vector3 location)
    {
        _checkPoint = location;
    }


    private void Reset()
    {
        _players =  Instantiate(Resources.Load("Players")) as GameObject;
        _players.transform.position = _checkPoint;
        _killer = _players.transform.GetChild(ClownIndex).GetChild(0).GetComponent<NewKiller>();
        Transform clown = _players.transform.GetChild(ClownIndex);
        EventManager.TriggerEvent("Reset", clown);
        cameraFollower.Follow = _players.transform.GetChild(ClownIndex);  //TO change Camera Follower to other object change index (lines 12-13);
        //_birdManager.clown = _players.transform.GetChild(ClownIndex);
    }

    // Update is called once per frame
    void Update()
    {
        if (_killer.Kill() & !withoutDeath)
        {
            StartCoroutine(kill());
        }
    }

    private IEnumerator kill()
    {
        yield return new WaitForSeconds(deathDelay);
        Destroy(_players);
        Reset();
    }
    
}