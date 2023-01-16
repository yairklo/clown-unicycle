using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NatanSpotLight : MonoBehaviour
{
    [SerializeField] private Transform clown;
    [SerializeField] private Transform camera;
    [SerializeField] private float delay;
    private float _xOffset;

    private Vector3 startPosition;

    private Vector3 VCameraPosition;

    private bool isOnGround;
    private bool isSeen;
    

    private void SetIsOnGround(bool a)
    {
        isOnGround = a;
    }
    
    private void SetIsSeen(bool a)
    {
        isSeen = a;
    }
    
    
    // Start is called before the first frame update
    void Start()
    {
        //transform.GetChild(0).GetComponent<SpotLightMovingScript>().Initialize(SetIsOnGround);
    }

    // Update is called once per frame
    void Update()
    {
        //set Spotlight x coordinate to always be on clown x coordinate.
        Vector3 spotLightPosition = transform.position;
        spotLightPosition.x = clown.transform.position.x;
        transform.position = spotLightPosition;
        
        // if clown is not on ground - move spotlight such that
        // the bottom circle of light will be out of lower camera view bound.
        
    }

}
