using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class TheEnd : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera camera;

    [SerializeField] private AnimationEvent _event;

    [SerializeField] private GameObject players;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (true)
        {
            
        }
        
    }

    private void OnEnable()
    {
        EventManager.StartListening("PointTaken", ActiveEndScene);
    }

    private void ActiveEndScene(object obj)
    {
        int i = (int)obj;
        if (i == 6)
        {
            transform.GetChild(0).gameObject.SetActive(true);
            camera.Follow = transform.GetChild(0);
        }
    }
}
