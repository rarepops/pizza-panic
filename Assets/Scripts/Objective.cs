using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * Current objective for this player
 */
public class Objective : MonoBehaviour {
    public GameObject goalPrefab;
    private GameObject goalObj;
    private MeshRenderer goalRend;

    public ResourceHandler resourceHandler;
    public Transform pickupSpot;

    public ObjectiveState state;
    public ResourceType objectiveType = ResourceType.None;
    public Transform[] resourceLocations;
    public Transform objectivePosition;

    private City city;
    public GameObject house;
    public PointAt arrow;

    private Vehicle vehicle;
    private PlayerInput player;

	public float deliverFuelBonus = 50f;

	// Use this for initialization
	void Start ()
    {
        resourceHandler = GameObject.FindObjectOfType<ResourceHandler>();   // Just to make sure. I PRESUME THAT ONLY ONE RESOURCEHANDLER EXIST
        city = FindObjectOfType<City>();
        vehicle = GetComponent<Vehicle>();
        player = GetComponent<PlayerInput>();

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
        float dist = 100000; // Fair dice of high randomness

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
        if (goalObj)
        {
            if (pickupSpot.childCount <= 0 || (pickupSpot.childCount > 0 && objectiveType != pickupSpot.GetChild(0).GetComponent<Resource>().type))
                goalRend.enabled = false;
            else
            {
                if (!goalRend.enabled)
                {
                    goalRend.enabled = true;
                }
            }
        }

        switch (state)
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
        Destroy(goalObj);

        vehicle.fuel = Mathf.Clamp(vehicle.fuel + deliverFuelBonus, 0, vehicle.fuelStartLevel);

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
        // ======================================================================
        // player.playerIndex
        // ======================================================================
        goalObj = Instantiate(goalPrefab, house.transform.position + (Vector3.up * 2.55f), goalPrefab.transform.rotation);
		goalObj.layer = LayerMask.NameToLayer("Camera " + (((int)player.playerIndex)+1).ToString());
        goalRend = goalObj.GetComponent<MeshRenderer>();
    }

    public bool HasPickedUpObjective()
    {
        bool pickedUp = false;

        if (state.Equals(ObjectiveState.Searching)) pickedUp = false;

        if (pickupSpot.childCount > 0 && objectiveType == pickupSpot.GetChild(0).GetComponent<Resource>().type) pickedUp = true;

        return pickedUp;
    }
}

public enum ObjectiveState
{
    Searching,
    Delivering
}
