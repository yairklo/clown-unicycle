using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    private ResetPlayers1 _checkPoint;
    // Start is called before the first frame update
    void Awake()
    {
        _checkPoint = GameObject.FindObjectOfType<ResetPlayers1>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        _checkPoint.SetCheckPoint(transform.position + Vector3.up);
        //Destroy(gameObject);
    }
}
