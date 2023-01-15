using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    private int life;
    private Image[] _images;


    private int maxLife;
    // Start is called before the first frame update
    void Start()
    {
        maxLife = transform.childCount;
        _images = new Image[maxLife];
        for (int i = 0; i < transform.childCount; i++)
        {
            _images[i] = transform.GetChild(i).GetComponent<Image>();
        }
    }

    private void OnEnable()
    {
        EventManager.StartListening("Reset", ChangeLife);
        EventManager.StartListening("LifeTaken", AddLife);
    }

    void AddLife(object obj)
    {
        int lifeToAdd = (int)obj;
        life = (life + lifeToAdd) > maxLife ? maxLife : life + lifeToAdd;
        FadeInLife(life);
    }

    private void ChangeLife(object obj)
    {
        if (obj == null)
            return;
        int newLife = (int)obj;
        if (newLife == life)
            return;
        if (newLife < life)
        {
            life = newLife;
            FadeOutLife(life);
            return;
        }
        life = newLife;
        FadeInLife(life);
    }

    void FadeOutLife(int lifeIndex)
    {
        for (int i = lifeIndex; i < maxLife; i++)
        {
            var temp = _images[i].color;
            _images[i].color = new Color(temp.r, temp.g, temp.b, 0.1f);
        }
    }

    void FadeInLife(int lifeIndex)
    {
        lifeIndex = lifeIndex > maxLife ? maxLife : lifeIndex;
        for (int i = 0; i < lifeIndex; i++)
        {
            var temp = _images[i].color;
            _images[i].color = new Color(temp.r, temp.g, temp.b, 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
