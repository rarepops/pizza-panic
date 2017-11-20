using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exchange : MonoBehaviour
{
    public Transform pickupSpot;
    
    private Rigidbody body;

	// Use this for initialization
	void Start ()
    {
        body = GetComponent<Rigidbody>();
	}

    void OnCollisionEnter(Collision collision)
    {
        //(FRANS) Look into the mechanic of Exchange
        if(collision.gameObject.CompareTag("Player"))
        {
            GameObject theirResource = collision.gameObject.GetComponent<Objective>().pickupSpot.GetChild(0).gameObject;
            if (!theirResource) return;

            GameObject myResource = pickupSpot.GetChild(0).gameObject;
            if (!myResource) return;


        }
    }
}
