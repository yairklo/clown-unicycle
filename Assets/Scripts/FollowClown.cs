using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class FollowClown : MonoBehaviour
{
    private Transform clown;
    [SerializeField] private Transform camera;

    private Vector3 startPosition;
    // Start is called before the first frame update
    void Start()
    {
        startPosition = new Vector3(0, transform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = camera.position.x * Vector3.right + startPosition;
        float angle = Vector3.Angle(Vector3.up, clown.position - transform.position);
        
        if (clown.position.x > transform.position.x)
        {
            transform.DORotate(Quaternion.Euler(0, 0, -angle).eulerAngles, 0.5f);
        }
        else if (clown.position.x < transform.position.x) 
        { 
            transform.DORotate(Quaternion.Euler(0, 0, angle).eulerAngles, 0.5f);
        }
        
        
        

    }
    
    void OnEnable ()
    {
        EventManager.StartListening ("Reset", SetClown);
    }

    void SetClown(object obj)
    {
        clown = (Transform)obj;
    }
    

}
