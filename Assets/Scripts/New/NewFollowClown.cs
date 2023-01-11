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
    // Start is called before the first frame update
    void Start()
    {
        startPosition = new Vector3(0, transform.position.y, transform.position.z);
    }

    // Update is called once per frame
    void Update()
    {
        cameraPosition = camera.position;
        transform.position = cameraPosition.x * Vector3.right + cameraPosition.y * Vector3.up + startPosition;
        float angle = Vector3.Angle(Vector3.down, clown.position - transform.position);
        
        if (clown.position.x > transform.position.x)
        {
            transform.DORotate(Quaternion.Euler(0, 0, angle).eulerAngles, delay);
        }
        else if (clown.position.x < transform.position.x) 
        { 
            transform.DORotate(Quaternion.Euler(0, 0, -angle).eulerAngles, delay);
        }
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
