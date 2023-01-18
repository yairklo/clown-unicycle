using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NatanSpotLight : MonoBehaviour
{
    [SerializeField] private Transform clown;
    // [SerializeField] private Transform ground;
    [SerializeField] private float spotLightOffset = 23.7f;
    [SerializeField] private LayerMask groundMask;


    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        var spotLightPosition = transform.position;
        //set Spotlight x coordinate to always be on clown x coordinate.
        spotLightPosition.x = clown.position.x;
        //set Spotlight y coordinate to always be on ground y coordinate.
        Debug.DrawLine(spotLightPosition, spotLightPosition + Vector3.down * 100,Color.red);
        var hit = Physics2D.Raycast(spotLightPosition, Vector2.down, 100f, groundMask);
        if (hit.collider != null)
        {
            // spotLightPosition.y = (spotLightPosition + Vector3.down * res.distance).y;
            spotLightPosition.y = hit.point.y + spotLightOffset;

        }
        transform.position = spotLightPosition;

    }
    
}
