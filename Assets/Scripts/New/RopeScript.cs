using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RopeScript : MonoBehaviour
{
    [SerializeField] private PlatformEffector2D cableEffector;
    private int colliderMask;
    
    
    // Start is called before the first frame update
    void Start()
    {
        colliderMask = cableEffector.colliderMask;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst"))
        {
            cableEffector.colliderMask = 0;

        }
        
    }

    private void OnTriggerExit2D(Collider2D other)
    { 
        if (other.CompareTag("ClownCatalyst"))
        {
            cableEffector.colliderMask = colliderMask;

        }
    }
}
