using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class balcony : MonoBehaviour
{
    [SerializeField] private PlatformEffector2D platformEffector;
    [SerializeField] private Collider2D _collider2D;
    
    private int colliderMask;
    
    
    // Start is called before the first frame update
    void Start()
    {
        colliderMask = platformEffector.colliderMask;
        _collider2D.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.enabled & col.gameObject.CompareTag("wheel"))
        {
            //Invoke(nameof(Helper2), 0.1f);
            _collider2D.enabled = true;
        }
        
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("wheel"))
        {
            //Invoke(nameof(Helper), 0.1f);
            _collider2D.enabled = false;
        }
    }

    void Helper()
    {
        platformEffector.colliderMask = colliderMask;
    }
    
    void Helper2()
    {
        platformEffector.colliderMask = 192;
    }


}
