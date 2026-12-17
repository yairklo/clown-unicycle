using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpLevel : MonoBehaviour
{
    private Transform[] levels;

    [SerializeField] private NewKiller clown;
    // Start is called before the first frame update
    void Start()
    {
        levels = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            levels[i] = transform.GetChild(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!VirtualKeys.GetKey(KeyCode.LeftControl))
        {
            return;
        }

        if (VirtualKeys.GetKeyDown(KeyCode.Alpha0))
        {
            EventManager.TriggerEvent("CheckPoint", levels[0].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha1))
        {
            EventManager.TriggerEvent("CheckPoint", levels[1].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha2))
        {
            EventManager.TriggerEvent("CheckPoint", levels[2].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha3))
        {
            EventManager.TriggerEvent("CheckPoint", levels[3].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha4))
        {
            EventManager.TriggerEvent("CheckPoint", levels[4].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha5))
        {
            EventManager.TriggerEvent("CheckPoint", levels[5].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha6))
        {
            EventManager.TriggerEvent("CheckPoint", levels[6].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha7))
        {
            EventManager.TriggerEvent("CheckPoint", levels[7].position);
            clown.ResetPlayer();
        }
        else if (VirtualKeys.GetKeyDown(KeyCode.Alpha8))
        {
            EventManager.TriggerEvent("CheckPoint", levels[8].position);
            clown.ResetPlayer();
        }
        
    }
}
