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

		SceneManager.LoadScene ("City");

	}
}