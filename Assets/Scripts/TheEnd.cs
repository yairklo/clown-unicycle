using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class TheEnd : MonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera camera;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
            EventManager.TriggerEvent("Freeze", null);
            transform.GetChild(0).gameObject.SetActive(true);
            camera.Follow = transform.GetChild(0);
            camera.LookAt = transform.GetChild(0);
            var ease = DOTween.To(
                () => camera.m_Lens.OrthographicSize,
                size => camera.m_Lens.OrthographicSize = size,
                2f, 1f
            );
            ease.SetEase(Ease.InOutCubic);
        }
    }
}
