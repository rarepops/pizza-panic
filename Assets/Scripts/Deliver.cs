using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Deliver : MonoBehaviour {
    public Transform pickupSpot;
    private Objective objective;


	// Use this for initialization
	void Start ()
    {
        objective = GetComponent<Objective>();

        if(!objective) Debug.LogWarning("Objective MonoBehaviour not found for " + name);
        if (!pickupSpot) Debug.LogWarning("Pickup Spot not set for " + name);
    }
	
	void OnTriggerEnter(Collider other)
    {
        if (pickupSpot.childCount == 0) return;
        if (!objective.HasPickedUpObjective()) return;

        if (objective.HasPickedUpObjective() && other.CompareTag("DeliverZone") && objective.objectiveHouse == other.gameObject){ 
            objective.Deliver();
        }
    }
}
