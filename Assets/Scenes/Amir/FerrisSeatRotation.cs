using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class FerrisSeatRotation : MonoBehaviour
{
    //public Transform wheel;
    private Transform _localTransform;
    private float _maxRot = 20;
    private float _minRot = -20;
    // Start is called before the first frame update
    void Start()
    {

        _localTransform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        LimitRot();
    }

    private void LimitRot()
    {
        var seatEulerAngles = _localTransform.rotation.eulerAngles;
        seatEulerAngles.z = seatEulerAngles.z  > 180 ? seatEulerAngles.z - 360 : seatEulerAngles.z;
        seatEulerAngles.z = Mathf.Clamp(seatEulerAngles.z, _minRot, _maxRot);
        _localTransform.rotation = Quaternion.Euler(seatEulerAngles);
    }
}
