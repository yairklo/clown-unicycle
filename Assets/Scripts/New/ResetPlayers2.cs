/*using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class ResetPlayers2 : MonoBehaviour
{
    [SerializeField] private float deathDelay;
    [SerializeField] private bool withoutDeath;
    [SerializeField] private GameObject gameOverCanvas;
    private bool isDead = false;
    private bool isFrozen = false;

    private Vector3 _checkPoint = Vector3.zero;
    [SerializeField] private NewKiller _killer;
    [SerializeField] private CapsuleCollider2D _capsuleCollider2D;
    


    //[SerializeField] private BirdManager _birdManager;

    void Start()
    {
        EventManager.TriggerEvent("Reset", null);
        if (!isFrozen)
        {
            DoFreeze();
        }
        isDead = false;
        InvokeRepeating(nameof(GetFps), 1, 1);
    }

    void GetFps()
    {
        Debug.Log("Fps: " + (int) (1f/Time.unscaledDeltaTime));
    }


    private void ResetPlayer()
    {
        _capsuleCollider2D.enabled = false;
        EventManager.TriggerEvent("Reset", null);
        if (!isFrozen)
        {
            DoFreeze();
        }
        isDead = false;
    }

    public bool IsDead()
    {
        return isDead;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isDead & Input.anyKeyDown)//(Input.GetKeyDown(KeyCode.A) | Input.GetKeyDown(KeyCode.D) |
                      //Input.GetKeyDown(KeyCode.LeftArrow) | Input.GetKeyDown(KeyCode.W) |
                      //Input.GetKeyDown(KeyCode.RightArrow)))
        {
            if (isFrozen)
            {
                isFrozen = false;
                _capsuleCollider2D.enabled = true;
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
        ResetPlayer();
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
    
}*/