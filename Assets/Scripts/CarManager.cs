using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarManager : MonoBehaviour {

	public GameObject[] cars;
	public GameObject[] playerCars;
	public GameObject[] playerIndexes;

	public GameObject spawnPoint;

	[HideInInspector]
	public int amountOfPlayers = 1;
	private int currentCarIndex = 0;

	// Use this for initialization
	void Start () {
		if(spawnPoint != null){
			SetCurrentCar (currentCarIndex, 0); //Set player1's car to be the current car index (starts as 0)
		}
	}

	/*
	 * Menu is navigated with mouse only
	 * 
	 * There are always four players and cars, but we only instatiate the amount selected
	 * 
	 * ONCE ALL PLAYERS ARE SET
	 * Each player needs a spawnpoint for their selected car
	 * Each player needs a car shown on their spawnpoint
	 * Each player needs buttons to change between cars
	 * There needs to be one button you press that instatiates the cars all players have currently selected and starts the game
	 * 
	 * 
	 * 
	 */

	public void SetCurrentCar(int carIndex, int playerIndex){

		if(playerCars [playerIndex] != null){ //Make sure that the spawnpoint is empty
			Destroy (playerCars [playerIndex].gameObject);
		}

		GameObject carPrefab = cars [carIndex]; //Put the car on the spawnpoint
		playerCars [playerIndex] = Instantiate<GameObject> (carPrefab, spawnPoint.transform.position, Quaternion.identity);
		currentCarIndex = carIndex;



	}

	public void StartGameWithCurrentCars(int carIndex, int playerIndex){



	}

	// Update is called once per frame
	void Update () {
		
	}
}
