using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class FrameScale : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private float _screenWidth;
    private float _screenHeight;
    private const float HeightToWidthRatio = 1920 / 1080f; 

    // Start is called before the first frame update
    void Start()
    {
        _screenHeight = cam.orthographicSize * 2;
        _screenWidth = _screenHeight * HeightToWidthRatio;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
