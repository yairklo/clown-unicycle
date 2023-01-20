using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cheerScript : MonoBehaviour
{
    [SerializeField] private AudioSource cheer;
    [SerializeField] private float cooldownTime = 10f;
    private bool inCooldown;
    
    private IEnumerator Cooldown()
    {
        //Set the cooldown flag to true, wait for the cooldown time to pass, then turn the flag to false
        inCooldown = true;
        yield return new WaitForSeconds(cooldownTime);
        inCooldown = false;
    }
 
    private void OnTriggerExit2D(Collider2D col)
    {
        //If the Cooldown coroutine is not currently running, play the sound and start a new cooldown
        if(!inCooldown)
        {
            cheer.Play();
            StartCoroutine(Cooldown());
        }
    }
}
