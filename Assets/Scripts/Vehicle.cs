/* Created by Rares Popa
 * Handles the systems needed for a vehicle to function
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class Vehicle : MonoBehaviour
{
	//XInputVaribles, 
	GamePadState state;
	GamePadState prevState;
	private PlayerIndex playerIndex = PlayerIndex.One;

    public float maxTorque = 100;
    public float maxBreakTorque = 200;
    public float maxSteeringAngle = 45;
    [Tooltip("How fast the wheels will turn. In angles per second.")]
    public float steeringResponse = 90;

    [Tooltip("Left = More Forward bias. Right = More Rear bias. Epsilon = 0.1")]
    [Range(0f, 1f)]
    public float torqueSplitRatio = 1f;

    public enum DriveType
    {
        FWD,
        RWD,
        AWD
    }

    public DriveType Drive
    {
        get
        {
            if (torqueSplitRatio <= 0.1f)
            {
                return DriveType.FWD;
            }
            if (torqueSplitRatio >= 0.9f)
            {
                return DriveType.RWD;
            }

            return DriveType.AWD;
        }
    }

    public float ForwardSplitRatio
    {
        get
        {
            if (Drive == DriveType.FWD)
            {
                return 1;
            }
            if (Drive == DriveType.RWD)
            {
                return 0;
            }
            return 1 - torqueSplitRatio;
        }
    }

    public float RearSplitRatio
    {
        get
        {
            if (Drive == DriveType.FWD)
            {
                return 0;
            }
            if (Drive == DriveType.RWD)
            {
                return 1;
            }
            return torqueSplitRatio;
        }
    }

    private WheelCollider m_wFR;
    private WheelCollider m_wFL;
    private WheelCollider m_wRR;
    private WheelCollider m_wRL;



    private void Awake()
    {
        foreach (Transform axle in transform)
        {
            if (axle.name.ToLower().Contains("front"))
            {
                foreach (Transform wheel in axle)
                {
                    if (wheel.name.ToLower().Contains("right"))
                    {
                        m_wFR = wheel.GetChild(0).gameObject.GetComponent<WheelCollider>();
                    }
                    else if (wheel.name.ToLower().Contains("left"))
                    {
                        m_wFL = wheel.GetChild(0).gameObject.GetComponent<WheelCollider>();
                    }
                }
            }
            else if (axle.name.ToLower().Contains("back"))
            {
                foreach (Transform wheel in axle)
                {
                    if (wheel.name.ToLower().Contains("right"))
                    {
                        m_wRR = wheel.GetChild(0).gameObject.GetComponent<WheelCollider>();
                    }
                    else if (wheel.name.ToLower().Contains("left"))
                    {
                        m_wRL = wheel.GetChild(0).gameObject.GetComponent<WheelCollider>();
                    }
                }
            }
        }
    }

	//Displays the stick values
	void OnGUI()
	{
		string text = string.Format ("Controller {0}\n", playerIndex);
		text += string.Format("Sticks \t Left \t {0}  {1} \n \t Right \t {2}  {3}\n", state.ThumbSticks.Left.X, state.ThumbSticks.Left.Y, state.ThumbSticks.Right.X, state.ThumbSticks.Right.Y);
		GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text);
	}

    private void Update()
    {
        //Debug.Log("Forward: " + ForwardSplitRatio * 100 + " Rear: " + RearSplitRatio * 100);

		//Update the controller state
		prevState = state;
		state = GamePad.GetState(playerIndex);


		Steer (state.ThumbSticks.Right.X); 
		if(state.ThumbSticks.Right.Y > 0){
			Accelerate (state.ThumbSticks.Right.Y);
		} else {
			Break (state.ThumbSticks.Right.Y); 
		}

//        if (Input.GetKey(KeyCode.A))
//        {
//            Steer(-1);
//        }
//        else if (Input.GetKey(KeyCode.D))
//        {
//            Steer(1);
//        }
//        else
//        {
//            Steer(0);
//        }
//
//        if (Input.GetKey(KeyCode.S))
//        {
//            Break(1);
//        }
//        else
//        {
//            Break(0);
//        }
//
//        if (Input.GetKey(KeyCode.W))
//        {
//            Accelerate(1);
//        }
//        else
//        {
//            Accelerate(0);
//        }
    }

    /// <summary>
    /// The vehicle will accelerate.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = max acceleration.</param>
    public void Accelerate(float amount = 1)
    {
        if (Drive == DriveType.AWD || Drive == DriveType.RWD)
        {
            if (m_wRR)
            {
                m_wRR.GetComponent<WheelCollider>().motorTorque = maxTorque * RearSplitRatio * amount;
            }
            if (m_wRL)
            {
                m_wRL.GetComponent<WheelCollider>().motorTorque = maxTorque * RearSplitRatio * amount;
            }
        }
        if (Drive == DriveType.AWD || Drive == DriveType.FWD)
        {
            if (m_wFR)
            {
                m_wFR.GetComponent<WheelCollider>().motorTorque = maxTorque * ForwardSplitRatio * amount;
            }
            if (m_wFL)
            {
                m_wFL.GetComponent<WheelCollider>().motorTorque = maxTorque * ForwardSplitRatio * amount;
            }
        }
    }

    /// <summary>
    /// Initiates the brakes of the vehicle.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = max breaking.</param>
    public void Break(float amount = 1)
    {
        if (m_wFR)
        {
            m_wFR.brakeTorque = amount * maxBreakTorque;
        }
        if (m_wFL)
        {
            m_wFL.brakeTorque = amount * maxBreakTorque;
        }
        if (m_wRR)
        {
            m_wRR.brakeTorque = amount * maxBreakTorque;
        }
        if (m_wRL)
        {
            m_wRL.brakeTorque = amount * maxBreakTorque;
        }
    }

    /// <summary>
    /// Steers the vehicle.
    /// </summary>
    /// <param name="direction">Negative=left. Positive=right.</param>
    /// <param name="amount">Normalized between 0 and 1. 1 = max steering.</param>
    public void Steer(float direction, float amount = 1)
    {
        if (m_wFR)
        {
            m_wFR.steerAngle = Mathf.MoveTowards(m_wFR.steerAngle, maxSteeringAngle * direction, steeringResponse * Time.deltaTime);
        }
        if (m_wFL)
        {
            m_wFL.steerAngle = Mathf.MoveTowards(m_wFL.steerAngle, maxSteeringAngle * direction, steeringResponse * Time.deltaTime);
        }
    }
}
