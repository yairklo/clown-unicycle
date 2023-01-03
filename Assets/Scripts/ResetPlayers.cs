using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class ResetPlayers : MonoBehaviour
{
    
    private Vector3 _checkPoint = Vector3.zero;
    private GameObject _players;
    private Killer _killer;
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
        _killer = _players.transform.GetChild(ClownIndex).GetChild(0).GetComponent<Killer>();
        cameraFollower.Follow = _players.transform.GetChild(ClownIndex);  //TO change Camera Follower to other object change index (lines 14-15);
        //_birdManager.clown = _players.transform.GetChild(ClownIndex);
    }

    // Update is called once per frame
    void Update()
    {
        if (_killer.Kill())
        {
            Destroy(_players);
            Reset();
        }
    }
    
}
