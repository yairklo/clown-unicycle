using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Stabilizers : MonoBehaviour
{
    [SerializeField] private Transform clownPosition;
    [SerializeField] private PointEffector2D stabilizer;
    [SerializeField] private float maxForceMagnitude = 30;
    [SerializeField] private float minForceMagnitude = 0;
    private float _clowmMaxRotation = 90;

    

    //[SerializeField] private float _maxRange = 0.1f;

    [SerializeField] private AnimationCurve curve; 

    // Start is called before the first frame update
    private void Awake()
    {
    }


    void Start()
    {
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
            stabilizer.forceMagnitude = reg();
            stabilizer.transform.localPosition = Vector3.right;
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            stabilizer.forceMagnitude = reg();
            stabilizer.transform.localPosition = Vector3.left;
        }
    }
    
    private float GetClownRotation() // rotation of clown in RADS, absolute value
    {
        float angle = (360 + clownPosition.rotation.eulerAngles.z)% 360;
        angle = angle >= 180 ? angle - 360 : angle;
        return MathF.Min(Math.Abs(clownPosition.rotation.eulerAngles.z), _clowmMaxRotation);
    }

    private float reg()  // function is f(x) = [1 - e^(x/90)] / (1-e) where x = getClownRotation()
    {
        return -minForceMagnitude - maxForceMagnitude * (1 - Mathf.Exp(GetClownRotation() / _clowmMaxRotation)) / (1 - Mathf.Exp(1));
    }
    
}
