using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CinemachineShake : MonoBehaviour
{
    //Make static instance of virtual camera for easy access.
    public static CinemachineShake Instance { get; private set; }
    
    private CinemachineVirtualCamera cinemachineVirtualCamera;
    private float shakeTimer;
    [SerializeField] private float strength = 2f;
    [SerializeField] private float howLong = 0.2f;

    private void Awake()
    {
        Instance = this;
        cinemachineVirtualCamera = GetComponent<CinemachineVirtualCamera>();
    }

    // shakes the camera at given intensity for given time.
    public void ShakeCamera(float intensity, float timer)
    {
        CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin =
            cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        //modify intensity
        cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = intensity;
        // to set shakeTimer value:
        shakeTimer = timer;
    }

    private void Update()
    {
        //TIMER
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0f)
            {
                //Time over!
                //set amplitude of noise back to 0
                CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin =
                    cinemachineVirtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
                cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = 0f;
            }
        }
    }

    //Cause camera to shake upon death of clown.
    private void OnEnable()
    {
        EventManager.StartListening("Death",(x)=> CinemachineShake.Instance.ShakeCamera(strength,howLong));

    }
}
