using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Collectable : MonoBehaviour
{
    [SerializeField] private int id;

    private float upDownTimer;
    [SerializeField] private float timeForMoving = 0.5f;
    private bool isUp = true;

    private Vector3 upPosition;
    private Vector3 downPosition;

    [SerializeField] private float distanceMove = 0.8f;
    // Start is called before the first frame update
    void Start()
    {
        upDownTimer = timeForMoving;
        upPosition = transform.position + Vector3.up*(distanceMove / 2);
        downPosition = transform.position + Vector3.down*(distanceMove / 2);
        transform.DOMove(upPosition, timeForMoving);
    }

    // Update is called once per frame
    void Update()
    {
        upDownTimer -= Time.deltaTime;
        if (upDownTimer <= 0)
        {
            transform.DOKill();
            upDownTimer = timeForMoving;
            Vector3 temp = isUp ? downPosition : upPosition;
            isUp = !isUp;
            transform.DOMove(temp, timeForMoving).SetEase(Ease.InOutSine);
        }
        //transform.DOMoveY(distanceMove, timeForMoving).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);

    }

    private void OnEnable()
    {
        EventManager.StartListening("Restart", (x)=> gameObject.SetActive(true));
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("ClownCatalyst") || col.CompareTag("wheel"))
        {
            EventManager.TriggerEvent("PointTaken", id);
            gameObject.SetActive(false);
            //Destroy(gameObject);
        }
    }
    
}
