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
        if(!isKeyboardControlled)
        {

            prevState = state;
            state = GamePad.GetState(playerIndex);

            vehicle.Steer(state.ThumbSticks.Right.X);
            //vehicle.Break (state.ThumbSticks.Right.Y);
            vehicle.Accelerate(state.Triggers.Right);
            vehicle.isBoosting = (int)state.Buttons.RightShoulder == 0;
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
