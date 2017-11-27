using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#
using UnityEngine.SceneManagement;

public class PlayerOptIn : MonoBehaviour {

	public GameObject carPrefab;
	[HideInInspector]
	private bool[] playerConnectionState = { true, false, false, false };
	public GameObject[] CarModels = new GameObject[4];
	private GamePadState[] gamePadStates = new GamePadState[4];

	public GameObject playerPrefab;
	public GameObject cameraPrefab;
	public GameObject arrowPrefab;
	private int amountOfPlayers;
	private bool gameStarted = false;



	void Awake(){
		DontDestroyOnLoad (this);
	}

	void Start(){
		for(int i = 1; i < 4; i++){
			CarModels [i].GetComponent<MeshRenderer> ().enabled = false;	
		}	
	}

	void Update(){	
		for(int i = 0; i < 4; i++){
			GamePadState prevState = gamePadStates[i];
			gamePadStates[i] = GamePad.GetState ((PlayerIndex) (i));

			if (prevState.Buttons.A == ButtonState.Released && gamePadStates[i].Buttons.A == ButtonState.Pressed){
				if(playerConnectionState [i] == false){
					playerConnectionState [i] = true;
					CarModels [i].GetComponent<MeshRenderer> ().enabled = true;
				} else {
					if(i != 0){
						CarModels [i].GetComponent<MeshRenderer> ().enabled = false;
					}
				}
			}
		}

		if(gamePadStates[0].Buttons.Start == ButtonState.Pressed){
			StartPlayerInstantiate ();

		}
	}

	public int GetAmountOfPlayers(){
		int value = 0;
		for(int i = 0; i < 4 ; i++){
			if (playerConnectionState [i] == true){
				value++;	
			}
		}
		return value;
	}

	public void StartPlayerInstantiate(){

		SceneManager.LoadScene ("CityWithStartMenu");


//		if (gameStarted)
//			return;
//
//		gameStarted = true;
//
//		City city = FindObjectOfType<City>();
//		CameraSplitter camSplit = GetComponent<CameraSplitter>();
//
//		List<Camera> cams = new List<Camera>();
//
//		int amount = 0;
//
//		for(int i = 0; i < GetAmountOfPlayers (); i++){
//			Debug.Log("Got there");
//
//			GamePadState state = GamePad.GetState((PlayerIndex)i);
//
//			if(state.IsConnected || i==0)
//			{
//				GameObject obj = Instantiate(playerPrefab, city.spawnPositions[i], Quaternion.identity);
//				obj.GetComponent<PlayerInput>().playerIndex = (PlayerIndex)i;
//				city.players.Add(obj.transform);
//
//				GameObject arw = Instantiate(arrowPrefab, city.spawnPositions[i], Quaternion.identity);
//				arw.GetComponent<PointAt>().parent = obj.transform;
//				obj.GetComponent<Objective>().arrow = arw.GetComponent<PointAt>();
//				arw.GetComponent<PointAt>().objective = obj.GetComponent<Objective>();
//
//				GameObject cam = Instantiate(cameraPrefab, city.spawnPositions[i] + (Vector3.back * 2), Quaternion.identity);
//				cams.Add(cam.GetComponent<Camera>());
//				RPGCamera rpg = cam.GetComponent<RPGCamera>();
//				rpg.Target = obj.transform;
//
//				amount++;
//			}
//		}
//
//		camSplit.cameras = cams.ToArray();
//		camSplit.ConfigureCameras(amount);
	}
}