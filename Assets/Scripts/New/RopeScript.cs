using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeScript : MonoBehaviour
{
    [SerializeField] private PlatformEffector2D cable;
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
        if (col.CompareTag("Clown"))
        {
            cable.colliderMask = 0;

        }
        
    }

    private void OnTriggerExit2D(Collider2D other)
    { 
        if (other.CompareTag("Clown"))
        {
            cable.colliderMask = 64;

        }
    }
}
