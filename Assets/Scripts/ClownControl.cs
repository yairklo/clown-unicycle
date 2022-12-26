using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClownControl : MonoBehaviour
{
    [SerializeField] private float force = 50;
    private SpringJoint2D _springJoint2D;
    private Rigidbody2D _rigidbody2D;
    // Start is called before the first frame update
    void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _springJoint2D = GetComponent<SpringJoint2D>();

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }
        
    }

    private void Jump()
    {
        _springJoint2D.enabled = false;
        _rigidbody2D.AddForce(transform.forward * force);
    } 
}
