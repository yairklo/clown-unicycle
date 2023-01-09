using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewBirdManager1 : MonoBehaviour
{
    private Bird _bird;

    [SerializeField] public Transform clown;

    [SerializeField] private float birdCreationRate;

    //[SerializeField] private float birdTimeLife;

    [SerializeField] private bool isActive;
    [SerializeField] private float distanceFromClownForDestroy = 13;


    //private bool oldIsActive; // for debug

    /*private void Awake()
    {
        oldIsActive = isActive;
    }*/

    // Start is called before the first frame update
    void Start()
    {
        var temp =  Instantiate(Resources.Load("Bird"),
            Vector3.down*30, Quaternion.identity) as GameObject;
        _bird = temp.GetComponent<Bird>();
        _bird.Initialize(CheckIfBirdOutOfScreen);

        StartCoroutine(CreateBird());
    }
    
    void CheckIfBirdOutOfScreen(float birdXPosition)
    {
        if (clown.position.x > birdXPosition + distanceFromClownForDestroy)
            _bird.StopActivity();
    }

    
    /*
    void OnEnable ()
    {
        EventManager.StartListening ("Reset", TurnOffBird);
        EventManager.StartListening("UnFreeze", (x)=>isActive = oldIsActive);
    }

    void TurnOffBird(object obj)
    {
        if (_bird != null)
            _bird.StopActivity();
        isActive = false;
    }
    */


    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst"))
        {
            isActive = true;
        }
    }
    
    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst"))
        {
            isActive = false;
        }
    }

    private IEnumerator CreateBird()
    {
        yield return new WaitForSeconds(birdCreationRate);
        if (isActive)
        {
            _bird.CreateBird(clown.position);
            //StartCoroutine(KellBird());
        }

        StartCoroutine(CreateBird());
    }

    /*private IEnumerator KellBird()
    {
        yield return new WaitForSeconds(birdTimeLife);
        _bird.GetComponent<Bird>().StopActivity();
    }*/
}
