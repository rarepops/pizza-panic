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
            if (pickupSpot.childCount >= 1)
            {
                // Drop everything, just in case we picked up more than one
                for (int i = pickupSpot.childCount - 1; i >= 0; i--)
                {
                    GameObject obj = pickupSpot.GetChild(i).gameObject;
                    obj.transform.parent = null;
                    obj.GetComponent<Rigidbody>().isKinematic = false;
                    obj.GetComponent<Rigidbody>().velocity =  GetComponent<Rigidbody>().velocity + (Vector3.up * 6f) + (UnityEngine.Random.onUnitSphere * 2);
                }
            }
        }
    }
}
