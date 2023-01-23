
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class soundScript : MonoBehaviour
{
    [SerializeField] private AudioSource looseLife;
    [SerializeField] private AudioSource deathSound;
    [SerializeField] private AudioSource aww;
    [SerializeField] private AudioSource collectedLifeSound;
    [SerializeField] private AudioSource collectedItemSound;
    [SerializeField] private AudioSource collectedItemSound2;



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
        EventManager.StartListening("LifeTaken",(x)=> collectedLifeSound.Play());
        EventManager.StartListening("LifeTaken",(x)=> collectedItemSound2.Play());
        EventManager.StartListening("PointTaken",(x)=> collectedItemSound.Play());
        EventManager.StartListening("PointTaken",(x)=> collectedItemSound2.Play());
        EventManager.StartListening("Death",(x)=> looseLife.Play());
        EventManager.StartListening("Death",(x)=> aww.Play());
        EventManager.StartListening("Restart",(x)=> deathSound.Play());
    }

}
