using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour {
    public Transform pickupSpot;

	// Use this for initialization
	void Start () {
        if (!pickupSpot)
            Debug.LogWarning("Pickup Spot not set for " + name);
	}

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Resource"))
        {
            // If we have any object picked up, then just drop them
            if (pickupSpot.childCount >= 1)
            {
                // Drop everything, just in case we picked up more than one
                for (int i = pickupSpot.childCount - 1; i >= 0; i--)
                {
                    pickupSpot.GetChild(i).GetComponent<Rigidbody>().isKinematic = false;
                    pickupSpot.GetChild(i).parent = null;
                }
            }

            // Pick up new object
            other.transform.parent = pickupSpot;
            other.transform.position = pickupSpot.transform.position;
            other.transform.rotation = other.transform.rotation;
            other.GetComponent<Rigidbody>().isKinematic = true;
        }
    }
}
