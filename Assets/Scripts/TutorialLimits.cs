using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialLimits : MonoBehaviour
{
    public Rigidbody2D clownRigidbody;
    public Rigidbody2D wheelRigidbody;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("wheel"))
        {
           // clownRigidbody.bodyType = RigidbodyType2D.Kinematic;
            //wheelRigidbody.bodyType = RigidbodyType2D.Kinematic;
        }
    }
}
