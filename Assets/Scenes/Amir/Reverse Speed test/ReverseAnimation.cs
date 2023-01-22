using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReverseAnimation : MonoBehaviour
{
    // Start is called before the first frame update
    public Animator animator;
    public float speed;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            speed -= 0.5f;
        }
        
        
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            speed += 0.5f;
        }
        
        animator.SetFloat("Speed", speed);
    }
}
