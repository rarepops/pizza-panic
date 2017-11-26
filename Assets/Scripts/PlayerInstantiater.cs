using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class PlayerInstantiater : MonoBehaviour {

	public GameObject playerPrefab;
	public int amountOfPlayers = 0;

	public PlayerIndex playerIndex = (PlayerIndex)1;
	public int guiOffSet = 150;
	GamePadState state;
	GamePadState prevState;

	// Use this for initialization
	void Start () {
		//state.IsConnected

		for(int i = 0; i < 4; i++){
			GamePadState state = GamePad.GetState((PlayerIndex)i);
			Debug.LogWarning (state.IsConnected);
			if(state.IsConnected){
				amountOfPlayers++;
			

				GameObject obj = Instantiate (playerPrefab, Vector3.zero, Quaternion.identity);
				obj.GetComponent<PlayerInput>().playerIndex = (PlayerIndex)i;
			}
		}
	}
}
