using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewBirdManager : MonoBehaviour
{
    private GameObject _bird;

    [SerializeField] public Transform clown;

    [SerializeField] private float birdCreationRate;

    [SerializeField] private float birdTimeLife;

    [SerializeField] private bool isActive;

    private bool oldIsActive; // for debug

    private void Awake()
    {
        oldIsActive = isActive;
    }

    // Start is called before the first frame update
    void Start()
    {
        _bird =  Instantiate(Resources.Load("Bird"),
            Vector3.down*30, Quaternion.identity) as GameObject;
        
        StartCoroutine(CreateBird());

        
    }
    
    void OnEnable ()
    {
        EventManager.StartListening ("Reset", TurnOffBird);
        EventManager.StartListening("UnFreeze", (x)=>isActive = oldIsActive);
    }

    void TurnOffBird(object obj)
    {
        if (_bird != null)
            _bird.GetComponent<Bird>().StopActivity();
        isActive = false;
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator CreateBird()
    {
        yield return new WaitForSeconds(birdCreationRate);
        if (isActive)
        {
            _bird.GetComponent<Bird>().CreateBird(clown.position);
            StartCoroutine(KellBird());
        }

        StartCoroutine(CreateBird());
    }

    private IEnumerator KellBird()
    {
        yield return new WaitForSeconds(birdTimeLife);
        _bird.GetComponent<Bird>().StopActivity();
    }
}
