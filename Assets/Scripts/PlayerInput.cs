using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;

public class PlayerInput : MonoBehaviour
{
    public Vehicle vehicle;
    public PlayerIndex playerIndex;
    public bool keyboardControl;




    private GamePadState state;
    private GamePadState prevState;

    private void Awake()
    {
        vehicle = GetComponent<Vehicle>();
    }

    private void Start()
    {
        vehicle.playerIndex = playerIndex;

    }

	public bool[] cheatCodeBooleans = new bool[5];
	public bool cheatCodeMode = false;

	//Right, A, Right, Left, Right, RB, Right, Left, A, Y

	void CheatCodesInput(GamePadState state, GamePadState prevState){

		if(state.Buttons.Y == ButtonState.Pressed) { cheatCodeBooleans [0] = true; }
		else if(state.Buttons.A == ButtonState.Pressed) { cheatCodeBooleans [1] = true; }
		else if(state.Buttons.RightShoulder == ButtonState.Pressed) { cheatCodeBooleans [2] = true; }
		else if(state.DPad.Left == ButtonState.Pressed) { cheatCodeBooleans [3] = true; }
		else if(state.DPad.Right == ButtonState.Pressed) { cheatCodeBooleans [4] = true; }

		bool check = true;
		for(int i = 0; i < 5; i++){
			if(cheatCodeBooleans [i] == false){ check = false; }
		}

		if(check){ vehicle.CheatCodesLOL (); cheatCodeMode = false; }
	}

    void Update()
    {
        if (!keyboardControl)
        {

            prevState = state;
            state = GamePad.GetState(playerIndex);

			//Activating cheat code mode
			if (prevState.Buttons.Start == ButtonState.Released && state.Buttons.Start == ButtonState.Pressed){
				if(cheatCodeMode){
					cheatCodeMode = false;
				} else {
					cheatCodeMode = true;
				}
			}

			if(cheatCodeMode){
				CheatCodesInput (state, prevState);
				return;
			}

			CheatCodesInput (state, prevState);

            vehicle.Steer(state.ThumbSticks.Left.X, state.ThumbSticks.Left.X);
 //           vehicle.Break(state.Triggers.Left);

            if (state.Triggers.Right > 0)
            {
                vehicle.Accelerate(state.Triggers.Right, state.Triggers.Right);
            }
			else if(state.Triggers.Left > 0)
			//else if (state.Buttons.LeftShoulder == 0)
            {
				vehicle.Accelerate(state.Triggers.Left * -1, state.Triggers.Left);
                //vehicle.Accelerate(-1);
            }
            else
            {
                vehicle.Accelerate(0);
            }

//            vehicle.isBoosting = state.Buttons.RightShoulder == 0;

            if (state.Buttons.Y == 0)
            {
                vehicle.ResetVehicle();
            }

            if (state.Buttons.B == 0)
            {
                vehicle.Horn();
            }

			if(state.Buttons.A == 0){
				vehicle.Break(0.5f);
			} else{
				vehicle.Break(0);
			}

			if(state.Buttons.X == 0){
				vehicle.isBoosting = true;
			} else{
				vehicle.isBoosting = false; 
			}
        }
        else
        {
            vehicle.Break(0);

            if (Input.GetKey(KeyCode.A))
            {
                vehicle.Steer(-1);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                vehicle.Steer(1);
            }
            else
            {
                vehicle.Steer(0);
            }

            if (Input.GetKey(KeyCode.S))
            {
                if (vehicle.CurrentSpeed < 1f)
                {
                    vehicle.Accelerate(-1);
                }
                else
                {
                    vehicle.Break(1);
                }
            }

            else if (Input.GetKey(KeyCode.W))
            {
                vehicle.Accelerate(1);
            }
            else
            {
                vehicle.Accelerate(0);
            }

            if (Input.GetKey(KeyCode.LeftShift))
            {
                vehicle.isBoosting = true;
            }
            else
            {
                vehicle.isBoosting = false;
            }

            if (Input.GetKeyDown(KeyCode.R))
            {
                vehicle.ResetVehicle();
            }

            if (Input.GetKeyDown(KeyCode.H))
            {
                vehicle.Horn();
            }
        }
    }
}
