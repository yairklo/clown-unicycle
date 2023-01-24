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
    [SerializeField] private Transform icon;
    [SerializeField] private float timeToTurnOff = 1;
    private bool isJumping = true;
    private bool isUp = true;
    private bool isSentToUI = false;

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
        if (isJumping)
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
            if (!isSentToUI)
            {
                EventManager.TriggerEvent("PointTaken", id);
                //transform.parent = icon;
                isJumping = false;
                transform.DOKill();
                //transform.DOLocalMove(Vector3.zero, 1f).SetEase(Ease.InCubic);
                transform.DOScale(Vector3.one * 0.08f, timeToTurnOff).SetEase(Ease.InCubic);
                Invoke(nameof(TurnOff), timeToTurnOff - 0.02f);
                isSentToUI = true;
            }
            //gameObject.SetActive(false);
            //Destroy(gameObject);
        }
    }

    private void TurnOff()
    {
        gameObject.SetActive(false);
    }

    

}
