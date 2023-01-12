using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class NewStabilizers : MonoBehaviour
{
    [SerializeField] private Transform basketCenter;
    [SerializeField] private Transform wheelCenter;
    private float _disFromWheel = 1;
    
    [SerializeField] private PointEffector2D stabilizer;
    [SerializeField] private float maxForceMagnitude = 30;
    [SerializeField] private float minForceMagnitude = 0;
    private const float BasketMaxangle = Mathf.PI/2;
    [SerializeField] private AnimationCurve curve;
    private Action<float> _checkDeath;
    private bool isFrozen = false;

    // Start is called before the first frame update
    private void Awake()
    {
    }

    internal void Initialize(Action<float> checkDeath)
    {
        _checkDeath = checkDeath;
    }
    
    void Start()
    {
        //_disFromWheel = 0.5f + wheelCenter.localScale.y/2;   // TODO verify
    }

    // Update is called once per frame
    void Update()
    {
        //_checkDeath(BasketAngle() * Mathf.Rad2Deg);
        if (isFrozen | (!Input.GetKey(KeyCode.RightArrow) & !Input.GetKey(KeyCode.LeftArrow))) /*| (Input.GetKey(KeyCode.D) & Input.GetKey(KeyCode.A))*/
        {
            stabilizer.forceMagnitude = 0;
            return;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            stabilizer.transform.localPosition = Vector3.right;
            stabilizer.forceMagnitude =  AnimationCurveRegulation();
        }
        
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            stabilizer.transform.localPosition = Vector3.left;
            stabilizer.forceMagnitude =  AnimationCurveRegulation();
        }
    }

    private float BasketRelativeHeight()  // relative to wheel center position, normalized according to rotation radius (values between 0 to 1 inclusive)
    {
        var wheelHeight = wheelCenter.position.y;
        return (Math.Max(basketCenter.position.y, wheelHeight) - wheelHeight) / _disFromWheel;
    }

    private float BasketAngle()  // relative to Y axis (absolut value between basket and y axis, always between 90 to 0)
    {
        return BasketMaxangle - Mathf.Asin(MathF.Min(BasketRelativeHeight(), 1));  // FIX: arcsin above 1 returns null
    }

    private float Exponentialregulation()  // function is f(x) = [1 - e^(x/90)] / (1-e) where x = getClownRotation()
    {
        return -minForceMagnitude - maxForceMagnitude * (1 - Mathf.Exp(BasketAngle() / BasketMaxangle)) / (1 - Mathf.Exp(1));
    }

    private float AnimationCurveRegulation()
    {
        return -minForceMagnitude - maxForceMagnitude * curve.Evaluate(BasketAngle()/BasketMaxangle);
    }

    private float CirclePositionRegulation()  // When closest to the ground, value is 1, when standing upright, value is 0
    {
        return -minForceMagnitude - maxForceMagnitude * (1 - BasketRelativeHeight());
    }
    
    void OnEnable ()
    {
        EventManager.StartListening ("Freeze", Freeze);
        EventManager.StartListening ("UnFreeze", UnFreeze);
    }

    void Freeze(object obj)
    {
        isFrozen = true;
    }

    void UnFreeze(object obj)
    {
        isFrozen = false;
    }
}