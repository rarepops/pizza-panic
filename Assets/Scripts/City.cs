using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class City : MonoBehaviour {
    public List<Vector3> factoryPosition;
    public List<Vector3> spawnPositions;
    public List<GameObject> houses;
    public List<Transform> players;

	// Use this for initialization
	void Start ()
    { 
	}
	
	// Update is called once per frame
	void Update () {
		
	}

    public GameObject GetRandomHouse()
    {
        return houses[UnityEngine.Random.Range(0, houses.Count - 1)];
    }

    public Vector3 GetRandomSpawnPosition()
    {
        return spawnPositions[UnityEngine.Random.Range(0, spawnPositions.Count - 1)];
    }

    public void ResetPositions()
    {
        factoryPosition = new List<Vector3>();
        spawnPositions = new List<Vector3>();
        houses = new List<GameObject>();
        players = new List<Transform>();
    }

    private void OnDrawGizmos()
    {
        foreach (Vector3 v in factoryPosition)
        {
            Gizmos.DrawWireSphere(v, 1);
            Gizmos.DrawIcon(v, "flag.png", true);
        }
        foreach (Vector3 v in spawnPositions)
        {
            Gizmos.DrawWireSphere(v, 1);
            Gizmos.DrawIcon(v, "car.png", true);
        }
        foreach(Transform v in players)
            Gizmos.DrawIcon(v.position, "player.png", true);
    }
}