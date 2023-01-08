using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorSpeedRegulator : MonoBehaviour
{

    public Rigidbody2D wheel;
    private Animator _pedaling;

    private const float _regulator = 10;
    // Start is called before the first frame update
    void Start()
    {
        _pedaling = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        _pedaling.speed = wheel.velocity.x / _regulator;
    }
}
