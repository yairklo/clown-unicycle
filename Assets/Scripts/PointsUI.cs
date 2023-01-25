using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointsUI : MonoBehaviour
{
    private Image[] _images;
    [Range(0,1)]
    [SerializeField] private float fadeOut;
    // Start is called before the first frame update
    void Start()
    {
        _images = new Image[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            _images[i] = transform.GetChild(i).GetComponent<Image>();
            var temp = _images[i].color;
            _images[i].color = new Color(temp.r, temp.g, temp.b, fadeOut);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        EventManager.StartListening("PointTaken", FadeIn);
        //EventManager.StartListening("Restart", FadeOutAll);
    }

    private void FadeIn(object obj)
    {
        int i = (int)obj;
        if (i >= transform.childCount)
            return;
        //var temp = _images[i].color;
        //_images[i].color = new Color(temp.r, temp.g, temp.b, 1);
        _images[i].enabled = false;
        transform.GetChild(i).GetChild(0).gameObject.SetActive(true);
    }

    private void FadeOutAll(object obj)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var temp = _images[i].color;
            _images[i].color = new Color(temp.r, temp.g, temp.b, fadeOut);
        }
    }
}
