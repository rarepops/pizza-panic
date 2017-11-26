using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * Current objective for this player
 */
public class Objective : MonoBehaviour {
    public ResourceHandler resourceHandler;
    public Transform pickupSpot;

    public ObjectiveState state;
    public ResourceType objective = ResourceType.None;

    private City city;
    public GameObject objectiveHouse;
    public PointAt arrow;

	// Use this for initialization
	void Start ()
    {
        resourceHandler = GameObject.FindObjectOfType<ResourceHandler>();   // Just to make sure. I PRESUME THAT ONLY ONE RESOURCEHANDLER EXIST
        city = FindObjectOfType<City>();

        StartCoroutine(SearchForNewObjective());
    }

    void FixedUpdate()
    {
        switch(state)
        {
            case ObjectiveState.Searching:
                {
                    if (pickupSpot.childCount > 0 && pickupSpot.GetChild(0).GetComponent<Resource>().type == objective)
                        state = ObjectiveState.Delivering;
                }
            break;
            case ObjectiveState.Delivering:
                {

                }
            break;
        }
	}

    public void Deliver()
    {
        resourceHandler.ResourceDelivered(pickupSpot.GetChild(0).GetComponent<Resource>());

        state = ObjectiveState.Searching;

        StartCoroutine(SearchForNewObjective());
    }

    IEnumerator SearchForNewObjective()
    {
        objective = ResourceType.None;
        yield return null;

        while(objective == ResourceType.None)
        {   
            objective = resourceHandler.RandomResourceTypeInPool();
            objectiveHouse = city.GetRandomHouse();
            arrow.target = objectiveHouse.transform;

            yield return null;
        }
        
    }

    public bool HasPickedUpObjective()
    {
        if (state.Equals(ObjectiveState.Searching)) return false;

        if (pickupSpot.childCount > 0 && objective == pickupSpot.GetChild(0).GetComponent<Resource>().type) return true;

        return false;
    }
}

public enum ObjectiveState
{
    Searching,
    Delivering
}
