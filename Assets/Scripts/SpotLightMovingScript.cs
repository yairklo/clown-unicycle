using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpotLightMovingScript : MonoBehaviour
{
    private Transform spotLight;
    private Action<bool> setIsOnGround;
    private Action<bool> setIsSeen;

    // Start is called before the first frame update
    void Start()
    {
        spotLight = transform.parent;
    }

    internal void Initialize(Action<bool> func)
    {
        setIsOnGround = func;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Ground"))
        {
            setIsOnGround(true);
        }
    }
    
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Ground"))
        {
            setIsOnGround(false);
        }
    }

}
