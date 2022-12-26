using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Stabilizers : MonoBehaviour
{
    [SerializeField] private Transform basketCenter;
    [SerializeField] private Transform wheelCenter;
    private float _disFromWheel;

    
    
    [SerializeField] private PointEffector2D stabilizer;
    [SerializeField] private float maxForceMagnitude = 30;
    [SerializeField] private float minForceMagnitude = 0;
    private const float BasketMaxangle = Mathf.PI/2;
    [SerializeField] private AnimationCurve curve; 

    // Start is called before the first frame update
    private void Awake()
    {
    }


    void Start()
    {
        _disFromWheel = 0.5f + wheelCenter.localScale.y/2;   // TODO verify
    }

    // Update is called once per frame
    void Update()
    {
        if ((!Input.GetKey(KeyCode.D) & !Input.GetKey(KeyCode.A)) /*| (Input.GetKey(KeyCode.D) & Input.GetKey(KeyCode.A))*/)
        {
            stabilizer.forceMagnitude = 0;
        }

        if (Input.GetKey(KeyCode.D))
        {
            stabilizer.forceMagnitude =  AnimationCurveRegulation();
            stabilizer.transform.localPosition = Vector3.right;
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            stabilizer.forceMagnitude =  AnimationCurveRegulation();
            stabilizer.transform.localPosition = Vector3.left;
        }
    }

    private float BasketRelativeHeight()  // relative to wheel center position, normalized according to rotation radius (values between 0 to 1 inclusive)
    {
        var wheelHeight = wheelCenter.position.y;
        return (Math.Max(basketCenter.position.y, wheelHeight) - wheelHeight) / _disFromWheel;
    }

    private float BasketAngle()  // relative to Y axis (absolut value between basket and y axis, always between 90 to 0)
    {
        return BasketMaxangle - Mathf.Asin(BasketRelativeHeight());
    }

    private float Exponentialregulation()  // function is f(x) = [1 - e^(x/90)] / (1-e) where x = getClownRotation()
    {
        return -minForceMagnitude - maxForceMagnitude * (1 - Mathf.Exp(BasketAngle() / BasketMaxangle)) / (1 - Mathf.Exp(1));
    }

    private float AnimationCurveRegulation()
    {
        Debug.Log(-minForceMagnitude - maxForceMagnitude * curve.Evaluate(BasketAngle()/BasketMaxangle));
        return -minForceMagnitude - maxForceMagnitude * curve.Evaluate(BasketAngle()/BasketMaxangle);
    }

    private float CirclePositionRegulation()  // When closest to the ground, value is 1, when standing upright, value is 0
    {
        return -minForceMagnitude - maxForceMagnitude * (1 - BasketRelativeHeight());
    }


}