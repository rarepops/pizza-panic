/* Created by Rares Popa
 * Handles the systems needed for a vehicle to function
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vehicle : MonoBehaviour
{
    public float maxTorque = 100;

    public float maxSteeringAngle = 45;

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

    private GameObject m_wFR;
    private GameObject m_wFL;
    private GameObject m_wRR;
    private GameObject m_wRL;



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
                        m_wFR = wheel.GetChild(0).gameObject;
                    }
                    else if (wheel.name.ToLower().Contains("left"))
                    {
                        m_wFL = wheel.GetChild(0).gameObject;
                    }
                }
            }
            else if (axle.name.ToLower().Contains("back"))
            {
                foreach (Transform wheel in axle)
                {
                    if (wheel.name.ToLower().Contains("right"))
                    {
                        m_wRR = wheel.GetChild(0).gameObject;
                    }
                    else if (wheel.name.ToLower().Contains("left"))
                    {
                        m_wRL = wheel.GetChild(0).gameObject;
                    }
                }
            }
        }
    }

    private void Update()
    {
        if (Drive == DriveType.AWD || Drive == DriveType.RWD)
        {
            m_wRL.GetComponent<WheelCollider>().motorTorque = maxTorque * RearSplitRatio;
            m_wRR.GetComponent<WheelCollider>().motorTorque = maxTorque * RearSplitRatio;
        }
        if (Drive == DriveType.AWD || Drive == DriveType.FWD)
        {
            m_wFL.GetComponent<WheelCollider>().motorTorque = maxTorque * ForwardSplitRatio;
            m_wFR.GetComponent<WheelCollider>().motorTorque = maxTorque * ForwardSplitRatio;
        }

        Debug.Log("Forward: " + ForwardSplitRatio * 100 + " Rear: " + RearSplitRatio * 100);

    }

    /// <summary>
    /// The vehicle will accelerate.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = max acceleration.</param>
    public void Accelerate(float amount = 1)
    {

    }

    private void Decelerate()
    {

    }

    /// <summary>
    /// Initiates the brakes of the vehicle.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = max breaking.</param>
    public void Break(float amount = 1)
    {

    }

    /// <summary>
    /// Steers the vehicle.
    /// </summary>
    /// <param name="direction">Negative=left. Positive=right.</param>
    /// <param name="amount">Normalized between 0 and 1. 1 = max steering.</param>
    public void Steer(float direction, float amount = 1)
    {

    }
}
