using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class NewResetPlayers : MonoBehaviour
{
    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;
    [SerializeField] private GameObject gameOverCanvas;
    private bool isDead = false;
    private bool isFrozen = false;
    private bool isKeyDown = false;

    private Vector3 _checkPoint = Vector3.zero;
    [SerializeField] private GameObject _players;
    [SerializeField] private NewKiller _killer;
    public CinemachineVirtualCamera cameraFollower;
    private const int ClownIndex = 0;
    private const int WheelIndex = 1;

    [SerializeField] private Camera _camera;

    //[SerializeField] private BirdManager _birdManager;

    void Start()
    {
        _players =  Instantiate(Resources.Load("Players"), _checkPoint, Quaternion.identity)
            as GameObject;
        Reset();
    }

    public void SetCheckPoint(Vector3 location)
    {
        _checkPoint = location;
    }
    

    public void Reset()
    {
        _killer = _players.transform.GetChild(ClownIndex).GetChild(0).GetComponent<NewKiller>();
        Transform clown = _players.transform.GetChild(ClownIndex);
        EventManager.TriggerEvent("Reset", clown);
        DoFreeze();
        cameraFollower.Follow = _players.transform.GetChild(ClownIndex); //TO change Camera Follower to other object change index (lines 12-13);
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) | Input.GetKeyDown(KeyCode.D) |
            Input.GetKeyDown(KeyCode.LeftArrow) | Input.GetKeyDown(KeyCode.UpArrow) |
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log("key down");
            if (isFrozen)
            {
                Debug.Log("UnFreeze event");
                isFrozen = false;
                EventManager.TriggerEvent("UnFreeze", _checkPoint);
            }
        }
        if (_killer.Kill() & !withoutDeath & !isDead)
        {
            isDead = true;
            if (!isFrozen)
            {
                DoFreeze();
            }
            StartCoroutine(kill());
        }
    }

    private IEnumerator kill()
    {
        yield return new WaitForSeconds(deathDelay);
        Reset();
    }

    private void DoFreeze()
    {
        isFrozen = true;
        EventManager.TriggerEvent("Freeze", _checkPoint);
    }
    
    /*private IEnumerator DoFreeze()
    {
        isFrozen = true;
        var clearFlags = _camera.clearFlags;
        var cullingMask = _camera.cullingMask;
        _camera.clearFlags = CameraClearFlags.Nothing;
        //yield return null;
        _camera.cullingMask = 0;
        
        yield return new WaitUntil(()=>isKeyDown);
        
        _camera.clearFlags = clearFlags;
        _camera.cullingMask = cullingMask;
        isFrozen = false;
    }
    
    IEnumerator FreezeCam()
    {
        //yield return null;
        Camera.main.clearFlags = CameraClearFlags.Nothing;
        yield return null;
        Camera.main.cullingMask = 0;
    }*/
    
    
    
}