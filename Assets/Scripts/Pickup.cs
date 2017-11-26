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
                    Rigidbody body = pickupSpot.GetChild(i).GetComponent<Rigidbody>();
                    body.isKinematic = false;
                    body.mass = 1;
                    pickupSpot.GetChild(i).parent = null;
                    body.velocity = GetComponent<Rigidbody>().velocity + (Vector3.up * 6f) + (UnityEngine.Random.onUnitSphere * 2);
                    pickupSpot.GetChild(i).transform.position = pickupSpot.position + (Vector3.up * 1.2f);
                }
            }

            // Pick up new object
            other.transform.parent = pickupSpot;
            other.transform.position = pickupSpot.position;
            other.transform.rotation = pickupSpot.rotation;
            other.GetComponent<Rigidbody>().isKinematic = true;
            other.GetComponent<Rigidbody>().mass = 0;

        }
    }
}
