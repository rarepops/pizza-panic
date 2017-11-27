using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pickup : MonoBehaviour {
    public Transform pickupSpot;
	public AudioClip pickupSound;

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
            if (pickupSpot.childCount > 0)
            {
                // Drop everything, just in case we picked up more than one
                for (int i = pickupSpot.childCount - 1; i >= 0; i--)
                {
                    Rigidbody body = pickupSpot.GetChild(i).GetComponent<Rigidbody>();
                    body.mass = 1;
                    body.isKinematic = false;
                    body.velocity = (Vector3.up * 6f) + (UnityEngine.Random.onUnitSphere);
                    pickupSpot.GetChild(i).transform.position = pickupSpot.position + (Vector3.up * .2f);
                    pickupSpot.GetChild(i).parent = null;

                }
            }

            // Pick up new object
            other.GetComponent<Rigidbody>().mass = 0;
            other.GetComponent<Rigidbody>().isKinematic = true;
            other.transform.position = pickupSpot.position;
            other.transform.rotation = pickupSpot.rotation;
            other.transform.parent = pickupSpot;
			if(pickupSound)
				AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        }
    }
}
