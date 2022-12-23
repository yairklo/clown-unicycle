using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stabilizers : MonoBehaviour
{
    [SerializeField] private PointEffector2D _stabilizer;

    [SerializeField] private float _maxRange = 0.1f;

    [SerializeField]private float _moveSpeed = 1;
    [SerializeField] private AnimationCurve _curve; 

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
        if (Input.GetKey(KeyCode.D))
        {
            _stabilizer.transform.localPosition += Vector3.right * _moveSpeed * Time.deltaTime;
        }
        
        if (Input.GetKey(KeyCode.A))
        {
            _stabilizer.transform.localPosition += Vector3.left * _moveSpeed * Time.deltaTime;
        }
    }

}
