using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class NewFollowClown : MonoBehaviour
{
    [SerializeField] private Transform clown;
    [SerializeField] private Transform camera;
    [SerializeField] private float delay;

    private Vector3 startPosition;

    private Vector3 cameraPosition;

    private bool isOnGround;
    private bool isSeen;
    

    private void SetIsOnGround(bool a)
    {
        isOnGround = a;
    }
    
    private void SetIsSeen(bool a)
    {
        isSeen = a;
    }
    
    
    // Start is called before the first frame update
    void Start()
    {
        //transform.GetChild(0).GetComponent<SpotLightMovingScript>().Initialize(SetIsOnGround);
        startPosition = new Vector3(0, transform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        //cameraPosition = camera.position;
        transform.position = clown.position.x * Vector3.right + startPosition;// + cameraPosition.y * Vector3.up ;

        if (isOnGround)
        {
            
        }
        /*float angle = Vector3.Angle(Vector3.down, clown.position - transform.position);
        
        if (clown.position.x > transform.position.x)
        {
            transform.DORotate(Quaternion.Euler(0, 0, angle).eulerAngles, delay);
        }
        else if (clown.position.x < transform.position.x) 
        { 
            transform.DORotate(Quaternion.Euler(0, 0, -angle).eulerAngles, delay);
        }*/
        /*float angle = Vector3.Angle(Vector3.up, clown.position - transform.position);
        
        if (clown.position.x > transform.position.x)
        {
            transform.DORotate(Quaternion.Euler(0, 0, -angle).eulerAngles, delay);
        }
        else if (clown.position.x < transform.position.x) 
        { 
            transform.DORotate(Quaternion.Euler(0, 0, angle).eulerAngles, delay);
        }*/
    }
    
    /*void OnEnable ()
    {
        EventManager.StartListening ("Reset", SetClown);
    }

    void SetClown(object obj)
    {
        clown = (Transform)obj;
    }*/
    

}
