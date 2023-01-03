using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Rope : MonoBehaviour
{
    //public GameObject connectedAbove, connectedBelow;
    //private HingeJoint2D _hingeJoint2D;
     public Rigidbody2D mainHook;
     public Rigidbody2D optionalHook = null;
     //public Transform rightHookTransform;
     public int linkNum = 100;   
    
    // Start is called before the first frame update
    void Start()
    {
        CreateRope();
        /*_hingeJoint2D = GetComponent<HingeJoint2D>();
        connectedAbove = _hingeJoint2D.connectedBody.gameObject;
        RopeSegment aboveSegment = connectedAbove.GetComponent<RopeSegment>();
        if (aboveSegment != null)
        {
            aboveSegment.connectedBelow = gameObject;
            float spriteBottom = connectedAbove.GetComponent<SpriteRenderer>().bounds.size.y;
            GetComponent<HingeJoint2D>().connectedAnchor = new Vector2(0, -spriteBottom);
        }
        else
        {
            GetComponent<HingeJoint2D>().connectedAnchor = new Vector2(0, 0);
        } */
    }


    private void CreateRope()
    {
        GameObject segment = null;
        Rigidbody2D prevSegment = mainHook;
        for (int i = 0; i < linkNum; i++)
        {
            segment = Instantiate(Resources.Load("RopeSegment")) as GameObject;
            segment.transform.position = transform.position;
            DistanceJoint2D dj2d = segment.GetComponent<DistanceJoint2D>();
            dj2d.enableCollision = false;
            dj2d.connectedBody = prevSegment;
            dj2d.autoConfigureConnectedAnchor = false;
            dj2d.anchor = Vector2.up * 0.5f;
            dj2d.connectedAnchor = Vector2.down * 0.3f;
            dj2d.autoConfigureDistance = false;
            dj2d.distance = (0.03f);
            prevSegment = segment.GetComponent<Rigidbody2D>();
        }

        if (optionalHook & segment != null)
        {
            DistanceJoint2D newDj2d = segment.AddComponent<DistanceJoint2D>();
            newDj2d.enableCollision = false;
            newDj2d.connectedBody = optionalHook;
            newDj2d.autoConfigureConnectedAnchor = false;
            newDj2d.anchor = Vector2.down * 0.5f;
            newDj2d.connectedAnchor = Vector2.zero;
            newDj2d.autoConfigureDistance = false;
            newDj2d.distance = (0.12f);
            
            

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
