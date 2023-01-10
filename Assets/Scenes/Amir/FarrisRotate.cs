using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FarrisRotate : MonoBehaviour
{
    public Transform _ferrisWheel;
    private float _rotationSpeed;
    
    // Update is called once per frame
    void Update()
    {
        _ferrisWheel.Rotate (Vector3.forward * (_rotationSpeed * Time.deltaTime));
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        _rotationSpeed = -10;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        _rotationSpeed = 0;
    }
}
