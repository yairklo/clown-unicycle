using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Pole : MonoBehaviour
{
    public GameObject ying;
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
        {
            if (col.gameObject.CompareTag("wheel") || (col.gameObject.CompareTag("Ground") && col.gameObject != ying))
            {
                if (ying)
                {
                    Destroy(ying);
                    ying = null;
                }
            }
        }
    }
}
