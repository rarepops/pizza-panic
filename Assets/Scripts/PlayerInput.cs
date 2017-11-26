using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;

public class PlayerInput : MonoBehaviour
{
    public Vehicle vehicle;
    public PlayerIndex playerIndex;
    public bool isKeyboardControlled;

    private GamePadState state;
    private GamePadState prevState;

    void Awake()
    {
        vehicle = GetComponent<Vehicle>();
    }

    private void Start()
    {
        vehicle.playerIndex = playerIndex;
    }

    void Update()
    {
        if (!isKeyboardControlled)
        {

            prevState = state;
            state = GamePad.GetState(playerIndex);

            vehicle.Steer(state.ThumbSticks.Left.X, state.ThumbSticks.Left.X);
            vehicle.Break(state.Triggers.Left);

            if (state.Triggers.Right > 0)
            {
                vehicle.Accelerate(state.Triggers.Right, state.Triggers.Right);
            }
            else if (state.Buttons.LeftShoulder == 0)
            {
                vehicle.Accelerate(-1);
            }
            else
            {
                vehicle.Accelerate(0);
            }

            vehicle.isBoosting = state.Buttons.RightShoulder == 0;

            if (state.Buttons.B == 0)
            {
                vehicle.ResetVehicle();
            }

            if (state.Buttons.A == 0)
            {
                vehicle.Horn();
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
                if (vehicle.CurrentSpeed < 0.1f)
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

    void OnGUI()
    {
        GUI.color = Color.red;
        string text = string.Format("Controller {0}\n", playerIndex);
        text += string.Format("Sticks \t Left \t {0}  {1} \n \t Right \t {2}  {3}\n", state.ThumbSticks.Left.X, state.ThumbSticks.Left.Y, state.ThumbSticks.Right.X, state.ThumbSticks.Right.Y);
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text);
    }
}
