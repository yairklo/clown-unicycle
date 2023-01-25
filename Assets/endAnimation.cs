using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using UnityEngine;

public class endAnimation : MonoBehaviour
{
    [SerializeField] private GameObject player;

    [SerializeField] private GameObject UIEndScreen;

    [SerializeField] private GameObject UIPoint;

    [SerializeField] private CinemachineVirtualCamera camera;

    [SerializeField] private float zoom = 1.5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TurnOffPlayer()
    {
        player.SetActive(false);
    }

    public void TurnOnUIEndScreen()
    {
        UIPoint.SetActive(false);
        UIEndScreen.SetActive(true);
    }

    public void ZoomIn()
    {
        var ease = DOTween.To(
            () => camera.m_Lens.OrthographicSize,
            size => camera.m_Lens.OrthographicSize = size,
            zoom, 1f
        );
        ease.SetEase(Ease.InOutCubic);
    }
}
