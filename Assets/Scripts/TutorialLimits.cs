using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialLimits : MonoBehaviour
{
    public Rigidbody2D wheelRigidbody;
    private bool _unfreeze;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        wheelRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("wheel"))
        {
            wheelRigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
        }
    }
}
