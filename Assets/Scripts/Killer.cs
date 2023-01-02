using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Killer : MonoBehaviour
{
    private bool _killMe; //false by default
    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Ground"))
        {
            _killMe = true;
        }
    }
    
    public bool Kill()
    {
        return _killMe;
    }
}
