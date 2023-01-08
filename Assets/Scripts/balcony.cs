using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class balcony : MonoBehaviour
{
    [SerializeField] private PlatformEffector2D platformEffector;
    private int colliderMask;
    
    
    // Start is called before the first frame update
    void Start()
    {
        colliderMask = platformEffector.colliderMask;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("wheel"))
        {
            Debug.Log("enter");
            platformEffector.colliderMask = 192;
        }
        
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("wheel"))
        {
            Debug.Log("exit");
            platformEffector.colliderMask = colliderMask;

        }
    }


}
