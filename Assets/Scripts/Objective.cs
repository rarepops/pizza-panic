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
    public ResourceType objectiveType = ResourceType.None;
    public Transform[] resourceLocations;
    public Transform objectivePosition;

    private City city;
    public GameObject house;
    public PointAt arrow;

	// Use this for initialization
	void Start ()
    {
        resourceHandler = GameObject.FindObjectOfType<ResourceHandler>();   // Just to make sure. I PRESUME THAT ONLY ONE RESOURCEHANDLER EXIST
        city = FindObjectOfType<City>();

        StartCoroutine(SearchForNewObjective());
    }
    private Transform FindNearestResourceOfObjectiveType()
    {
        List<Transform> trans = new List<Transform>();
        for(int i = 0; i < resourceHandler.resourcePool.Count;i++)
        {
            trans.Add(resourceHandler.resourcePool[i].transform);
        }
        resourceLocations = trans.ToArray();

        if (resourceLocations.Length <= 0)
            return null;

        Transform t = null;
        float dist = 100000;

        for(int i = 0; i < resourceLocations.Length;i++)
        {
            if (resourceLocations[i].GetComponent<Resource>().type != objectiveType) continue;

            float newDist = Vector3.Distance(resourceLocations[i].position, transform.position);
            if (newDist < dist)
            {
                dist = newDist;
                t = resourceLocations[i];
            }
        }

        return t;
    }

    void FixedUpdate()
    {
        switch(state)
        {
            case ObjectiveState.Searching:
                {
                    objectivePosition = FindNearestResourceOfObjectiveType();

                    if (pickupSpot.childCount > 0 && pickupSpot.GetChild(0).GetComponent<Resource>().type == objectiveType) { 
                        state = ObjectiveState.Delivering;
                        objectivePosition = house.transform;
                    }
                }
            break;
            case ObjectiveState.Delivering:
                {
                    if (pickupSpot.childCount <= 0 || objectiveType != pickupSpot.GetChild(0).GetComponent<Resource>().type)
                    {
                        state = ObjectiveState.Searching;
                    }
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
        objectiveType = ResourceType.None;
        yield return new WaitForEndOfFrame();

        while(objectiveType == ResourceType.None)
        {   
            objectiveType = resourceHandler.RandomResourceTypeInPool();

            yield return new WaitForEndOfFrame();
        }

        house = city.GetRandomHouse();
    }

    public bool HasPickedUpObjective()
    {
        if (state.Equals(ObjectiveState.Searching)) return false;

        if (pickupSpot.childCount > 0 && objectiveType == pickupSpot.GetChild(0).GetComponent<Resource>().type) return true;

        return false;
    }
}

public enum ObjectiveState
{
    Searching,
    Delivering
}
