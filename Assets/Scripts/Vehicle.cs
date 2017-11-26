/* Created by Rares Popa
 * Handles the systems needed for a vehicle to function
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#

public class Vehicle : MonoBehaviour
{
    public PlayerIndex playerIndex;

    [Tooltip("In kmph.")]
    public float maxSpeed = 160;
    public float maxTorque = 100;
    public float maxBoostTime = 5f;
    [Range(0.1f, 5f)]
    [Tooltip("The percentage of torque that is added when boosting.")]
    public float boostTorquePercentage = 0.2f;
    [Tooltip("The time it takes for boost to start regenerating.")]
    public float boostRegenTimeout = 2;
    public float maxBreakTorque = 200;
    public float maxSteeringAngle = 45;
    [Tooltip("How fast the wheels will turn. In angles per second.")]
    public float steeringResponse = 90;
    public float downforceMultiplier = 1;
    [Tooltip("Left = More Forward bias. Right = More Rear bias. Epsilon = 0.1")]
    [Range(0f, 1f)]
    public float torqueSplitRatio = 1f;

    public bool isBoosting;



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

    /// <summary>
    /// Returns the normalized boost percentage.
    /// </summary>
    public float BoostPercentage
    {
        get
        {
            return m_currentBoostTime / maxBoostTime;
        }
    }

    public float SpeedPercentage
    {
        get
        {
            return CurrentSpeed / maxSpeed;
        }
    }

    /// <summary>
    /// Returns the current speed in kmph.
    /// </summary>
    public float CurrentSpeed
    {
        get
        {
            if (m_rb)
            {
                return m_rb.velocity.magnitude * 3.6f;
            }
            return 0;
        }
    }

    public float CalculatedDownforce
    {
        get
        {
            return CurrentSpeed * downforceMultiplier;
        }
    }

    public bool CanBoost
    {
        get
        {
            return m_currentBoostTime > 0 ? true : false;
        }
    }

    private WheelCollider m_wFR;
    private WheelCollider m_wFL;
    private WheelCollider m_wRR;
    private WheelCollider m_wRL;

    //XInputVaribles,
    private GamePadState state;
    private GamePadState prevState;

    [Space(10)]
    [Header("Monitoring - do not modify below this")]
    [SerializeField]
    private float m_currentBoostTime;
    [SerializeField]
    private float m_vehicleResetTimeout;
    private float m_currentBoostRegenTimeout;

    [SerializeField]
    private List<AudioClip> m_horns = new List<AudioClip>();
    private AudioSource m_hornSource;
    private AudioSource m_engineSource;
    private Rigidbody m_rb;

    private void Awake()
    {
        m_rb = GetComponent<Rigidbody>();

        m_engineSource = GetComponent<AudioSource>();
        m_horns = new List<AudioClip>(Resources.LoadAll<AudioClip>("Sounds/Horns"));

        foreach (Transform comp in transform)
        {
            if (comp.name.ToLower().Contains("collider"))
            {
                foreach (Transform axle in comp)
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
            else if (comp.name.ToLower().Contains("model"))
            {
                foreach (Transform axle in comp)
                {
                    // TODO: Add support for wheel models.
                }
            }
            else if (comp.name.ToLower().Contains("horn"))
            {
                m_hornSource = comp.GetComponent<AudioSource>();
            }
        }
    }

    //Displays the stick values
    void OnGUI()
    {
        string text = string.Format("Controller {0}\n", playerIndex);
        text += string.Format("Sticks \t Left \t {0}  {1} \n \t Right \t {2}  {3}\n", state.ThumbSticks.Left.X, state.ThumbSticks.Left.Y, state.ThumbSticks.Right.X, state.ThumbSticks.Right.Y);
        GUI.Label(new Rect(0, 0, Screen.width, Screen.height), text);
    }

    private void Update()
    {
        EngineSound();

        if (!isBoosting)
        {
            // If is not boosting, will try to regenerate if the timeout has elapsed.
            if (m_currentBoostRegenTimeout < 0)
            {
                m_currentBoostTime += Time.deltaTime;
            }
            else
            {
                m_currentBoostRegenTimeout -= Time.deltaTime;
            }
        }
        else
        {
            m_currentBoostRegenTimeout = boostRegenTimeout;
            m_currentBoostTime -= Time.deltaTime;
        }
        m_currentBoostTime = Mathf.Clamp(m_currentBoostTime, 0, maxBoostTime);

        if(m_vehicleResetTimeout>0)
        {
            m_vehicleResetTimeout -= Time.deltaTime;
        }
        Debug.Log(m_vehicleResetTimeout);
        //Update the controller state
        prevState = state;
        state = GamePad.GetState(playerIndex);

        Steer(state.ThumbSticks.Right.X);
        if (state.ThumbSticks.Right.Y > 0)
        {
            Accelerate(state.ThumbSticks.Right.Y);
        }
        else
        {
            Break(state.ThumbSticks.Right.Y);
        }

        Break(0);

        if (Input.GetKey(KeyCode.A))
        {
            Steer(-1);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            Steer(1);
        }
        else
        {
            Steer(0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            if (CurrentSpeed < 5)
            {
                Accelerate(-1);
            }
            else
            {
                Break(1);
            }
        }

        else if (Input.GetKey(KeyCode.W))
        {
            Accelerate(1);
        }
        else
        {
            Accelerate(0);
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            isBoosting = true;
        }
        else
        {
            isBoosting = false;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetVehicle();
        }

        if(Input.GetKeyDown(KeyCode.H))
        {
            Horn();
        }
    }

    private void FixedUpdate()
    {
        m_rb.AddForce(-m_rb.transform.up * CalculatedDownforce, ForceMode.Force);
    }

    private void OnDrawGizmos()
    {
        if (m_rb)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(m_rb.transform.position, m_rb.transform.position + m_rb.transform.up * CalculatedDownforce);
        }
    }

    /// <summary>
    /// The vehicle will accelerate.
    /// </summary>
    /// <param name="direction">Positive = forwards. Negative = reverse.</param>
    /// <param name="amount">Normalized between 0 and 1. 1 = max acceleration.</param>
    public void Accelerate(float direction, float amount = 1)
    {
        if (direction != 0)
        {
            direction = Mathf.Sign(direction);
        }
        amount = Mathf.Clamp01(amount);
        //Debug.Log("Acceleration: " + direction + " " + amount);

        if (Drive == DriveType.AWD || Drive == DriveType.RWD)
        {
            if (m_wRR)
            {
                m_wRR.GetComponent<WheelCollider>().motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * RearSplitRatio * amount;
            }
            if (m_wRL)
            {
                m_wRL.GetComponent<WheelCollider>().motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * RearSplitRatio * amount;
            }
        }
        if (Drive == DriveType.AWD || Drive == DriveType.FWD)
        {
            if (m_wFR)
            {
                m_wFR.GetComponent<WheelCollider>().motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * ForwardSplitRatio * amount;
            }
            if (m_wFL)
            {
                m_wFL.GetComponent<WheelCollider>().motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * ForwardSplitRatio * amount;
            }
        }
    }

    /// <summary>
    /// Initiates the brakes of the vehicle.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = max breaking.</param>
    public void Break(float amount = 1)
    {
        amount = Mathf.Clamp01(amount);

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
        if (direction != 0)
        {
            direction = Mathf.Sign(direction);
        }
        amount = Mathf.Clamp01(amount);
        //Debug.Log("Steer: " + direction + " " + amount);

        if (m_wFR)
        {
            m_wFR.steerAngle = Mathf.MoveTowards(m_wFR.steerAngle, maxSteeringAngle * direction, steeringResponse * Time.deltaTime);
        }
        if (m_wFL)
        {
            m_wFL.steerAngle = Mathf.MoveTowards(m_wFL.steerAngle, maxSteeringAngle * direction, steeringResponse * Time.deltaTime);
        }


    }

    public void ResetVehicle()
    {
        if (m_vehicleResetTimeout <= 0)
        {
            m_rb.Sleep();
            m_rb.velocity = Vector3.zero;

            transform.position += new Vector3(0, 2 * transform.localScale.x, 0);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);

            m_vehicleResetTimeout = 4;
        }
    }

    public void Horn()
    {
        if(!m_hornSource.isPlaying)
        {
            m_hornSource.clip = m_horns[Random.Range(0, m_horns.Count - 1)];
            m_hornSource.pitch = 1 + Random.Range(-0.075f, 0.075f);
            m_hornSource.Play();
        }
    }

    public void EngineSound()
    {
        m_engineSource.pitch = 0.5f + SpeedPercentage / 2f;
        m_engineSource.volume = 0.1f + SpeedPercentage ;
    }
}
