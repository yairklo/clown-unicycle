using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NatanSpotLight : MonoBehaviour
{
    [SerializeField] private Transform clown;
    // [SerializeField] private Transform ground;
    [SerializeField] private float spotLightOffset = 26.5f;
    [SerializeField] private Transform initialGround;
    private Transform _currGround;

    

    
    
    
    // Start is called before the first frame update
    void Start()
    {
        _currGround = initialGround;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 spotLightPosition = transform.position;
        //set Spotlight x coordinate to always be on clown x coordinate.
        spotLightPosition.x = clown.position.x;
        //set Spotlight y coordinate to always be on ground y coordinate.
        spotLightPosition.y = _currGround.position.y + spotLightOffset;
        transform.position = spotLightPosition;

        
        // if clown is not on ground - move spotlight such that
        // the bottom circle of light will be out of lower camera view bound.
        
    }


    private void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log("Trigger activated by object with tag: " + col.gameObject.tag);
        _currGround = col.transform;
        }
}
