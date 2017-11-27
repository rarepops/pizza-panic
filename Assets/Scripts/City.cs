using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class City : MonoBehaviour {
    public List<Vector3> factoryPosition;
    public List<Vector3> spawnPositions;
    public List<GameObject> houses;
    public List<Transform> players;

    public bool startedRestart;

	// Use this for initialization
	void Start ()
    { 

	}
	
	// Update is called once per frame
	void Update ()
    {
        if (startedRestart)
        {
            return;
        }
        else
        {
            bool onePlayerLost = false;
          
            for(int i = 0; i < players.Count;i++)
            {
                if (players[i].GetComponent<Vehicle>().fuel <= players[i].GetComponent<Vehicle>().fuelStartLevel / 2) { 
                    onePlayerLost = true;
                    break;
                }
            }

            if (onePlayerLost)
                StartCoroutine(RestartGame());
        }
	}

    private IEnumerator RestartGame()
    {
        yield return new WaitForSeconds(5);

        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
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