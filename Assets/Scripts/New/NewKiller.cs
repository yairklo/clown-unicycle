using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewKiller : MonoBehaviour
{
    private bool _killMe; //false by default
    [SerializeField] private NewStabilizers _stabilizers;
    [SerializeField] private float deathAngle;

    private void Start()
    {
        _stabilizers.Initialize(CheckDeath);
    }

    private void CheckDeath(float angle)
    {
        /*Debug.Log(angle);
        if (angle > deathAngle)
            _killMe = true;*/
    }
    
    
    private void OnCollisionEnter2D(Collision2D col)
    {
        //Debug.Log(col.gameObject.tag);
        if (col.enabled & (col.gameObject.CompareTag("Ground")
            || col.gameObject.CompareTag("Jumpable & Deadly")
            || col.gameObject.CompareTag("Deadly Only")))
        {
            _killMe = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Ground")
            || col.gameObject.CompareTag("Jumpable & Deadly")
            || col.gameObject.CompareTag("Deadly Only"))
        {
            _killMe = true;
        }  
    }


    public bool Kill()
    {
        return _killMe;
    }
    
    void OnEnable ()
    {
        EventManager.StartListening ("Reset", (x)=>_killMe = false);
    }
}