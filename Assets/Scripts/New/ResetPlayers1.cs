using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class ResetPlayers1 : MonoBehaviour
{
    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;
    [SerializeField] private GameObject gameOverCanvas;
    private bool isDead = false;
    private bool isFrozen = false;
    private bool isKeyDown = false;

    private Vector3 _checkPoint = Vector3.zero;
    [SerializeField] private NewKiller _killer;
    


    //[SerializeField] private BirdManager _birdManager;

    void Start()
    {
        Reset();
        InvokeRepeating(nameof(GetFps), 1, 1);
    }

    void GetFps()
    {
        Debug.Log((int) (1f/Time.unscaledDeltaTime));
    }


    public void Reset()
    {
        EventManager.TriggerEvent("Reset", null);
        DoFreeze();
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.A) | Input.GetKeyDown(KeyCode.D) |
             Input.GetKeyDown(KeyCode.LeftArrow) | Input.GetKeyDown(KeyCode.W) |
             Input.GetKeyDown(KeyCode.RightArrow)) & !isDead)
        {
            if (isFrozen)
            {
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

    void OnEnable()
    {
        EventManager.StartListening("CheckPoint", (x)=> _checkPoint = (Vector3)x);
    }
    
}