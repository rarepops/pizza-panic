using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class PlayerOptIn : MonoBehaviour {

	public GameObject carPrefab;
	//[HideInInspector]
	public bool[] playerConnectionState = { false, false, false, false };
	public GameObject[] CarModels = new GameObject[4];
	private GamePadState[] gamePadStates = new GamePadState[4];

	void Start(){
		for(int i = 0; i < 4; i++){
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
					playerConnectionState [i] = false;
					CarModels [i].GetComponent<MeshRenderer> ().enabled = false;

				}
			}
		}
	}
}