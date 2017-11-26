using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;

public class PlayerInput : MonoBehaviour {

	public Vehicle vehicle;
	public PlayerIndex playerIndex;
	GamePadState state;
	GamePadState prevState;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		prevState = state;
		state = GamePad.GetState(playerIndex);

		vehicle.Steer (state.ThumbSticks.Right.X);
		//vehicle.Break (state.ThumbSticks.Right.Y);
		vehicle.Accelerate (state.ThumbSticks.Right.Y);
	}
		
	void OnGUI()
	{
		GUI.color = Color.red;
		string text = string.Format("Controller {0}\n", playerIndex);
		text += string.Format("Sticks \t Left \t {0}  {1} \n \t Right \t {2}  {3}\n", state.ThumbSticks.Left.X, state.ThumbSticks.Left.Y, state.ThumbSticks.Right.X, state.ThumbSticks.Right.Y);
		GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text);
	}
}
