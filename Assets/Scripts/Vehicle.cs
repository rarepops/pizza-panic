/* Created by Rares Popa
 * Handles the systems needed for a vehicle to function
*/

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure; // Required in C#
using UnityEngine.UI;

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


	public float fuelStartLevel = 100.0f;
	public float fuelTickRate = 1.0f;
	public float fuelTickRateIncreaseOverTime = 0.1f;
	public Image fuelMeter, stripes;
    public float fuel;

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

    public float CalculatedMaxSpeed
    {
        get
        {
            return maxSpeed * (isBoosting ? 1.1f : 1f);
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
                return transform.InverseTransformDirection(m_rb.velocity).z * 3.6f;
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

    [Space(10)]
    [Header("Monitoring - do not modify below this")]
    [SerializeField]
    private float m_currentBoostTime;
    [SerializeField]
    private float m_vehicleResetTimeout = 4;
    private float m_currentBoostRegenTimeout;

    [SerializeField]
    private List<AudioClip> m_horns = new List<AudioClip>();
    private AudioSource m_hornSource;
    private AudioSource m_engineSource;
    private AudioSource m_tireScreechingSource;
    private AudioSource m_boostSource;
    private Rigidbody m_rb;

    private void Awake()
    {
        m_rb = GetComponent<Rigidbody>();

        m_engineSource = GetComponent<AudioSource>();

        m_horns = new List<AudioClip>(Resources.LoadAll<AudioClip>("Sounds/Horns"));
        Helper.Shuffle(m_horns);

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
            else if (comp.name.ToLower().Contains("sound"))
            {
                foreach (Transform sound in comp)
                {
                    if (sound.name.ToLower().Contains("horn"))
                    {
                        m_hornSource = sound.GetComponent<AudioSource>();
                    }
                    else if (sound.name.ToLower().Contains("screech"))
                    {
                        m_tireScreechingSource = sound.GetComponent<AudioSource>();
                    }
                    else if (sound.name.ToLower().Contains("boost"))
                    {
                        m_boostSource = sound.GetComponent<AudioSource>();
                    }
                }
            }
        }
    }

	public void CheatCodesLOL(){
		fuelTickRate = 0.0f;
		fuelTickRateIncreaseOverTime = 0.0f;
	}

	private void Start() {
		fuel = fuelStartLevel;
		InvokeRepeating("IncreaseTickRate", 1.0f, 1.0f);
	}

	private void IncreaseTickRate(){
		fuelTickRate += fuelTickRateIncreaseOverTime;
	}

	private void Update()
    {

		fuel -= fuelTickRate * Time.deltaTime;
		fuelMeter.fillAmount = Mathf.Clamp((fuel / fuelStartLevel), 0, 1);

        if(fuel <= fuelStartLevel / 2)
        {
            if (!stripes.GetComponent<Image>().enabled)
                stripes.GetComponent<Image>().enabled = true;
            return;
        }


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

        if (m_vehicleResetTimeout > 0)
        {
            m_vehicleResetTimeout -= Time.deltaTime;
        }

        m_boostSource.volume = isBoosting ? 1 : 0;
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
    /// The vehicle will accelerate forward/reverse.
    /// </summary>
    /// <param name="direction">Positive = forwards. Negative = reverse.</param>
    /// <param name="amount">Normalized between 0 and 1. 1 = maximum.</param>
    public void Accelerate(float direction, float amount = 1)
    {
        if (fuel <= fuelStartLevel / 2)
            return;

        if (direction != 0)
        {
            direction = Mathf.Sign(direction);
        }
        amount = Mathf.Clamp01(Mathf.Abs(amount));

        //Debug.Log("Acceleration: " + direction + " " + amount);
        //Debug.Log("Speed: " + CurrentSpeed);

        if ((direction > 0 && CurrentSpeed <= maxSpeed) || (direction < 0 && CurrentSpeed > -maxSpeed * 0.1f))
        {
            if (Drive == DriveType.AWD || Drive == DriveType.RWD)
            {
                if (m_wRR)
                {
                    m_wRR.motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * RearSplitRatio * amount;
                }
                if (m_wRL)
                {
                    m_wRL.motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * RearSplitRatio * amount;
                }
            }
            if (Drive == DriveType.AWD || Drive == DriveType.FWD)
            {
                if (m_wFR)
                {
                    m_wFR.motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * ForwardSplitRatio * amount;
                }
                if (m_wFL)
                {
                    m_wFL.motorTorque = direction * maxTorque * (1 + (isBoosting && CanBoost ? boostTorquePercentage : 0)) * ForwardSplitRatio * amount;
                }
            }
        }
        else
        {
            if (m_wRR)
            {
                m_wRR.motorTorque = 0;
            }
            if (m_wRL)
            {
                m_wRL.motorTorque = 0;
            }

            if (m_wFR)
            {
                m_wFR.motorTorque = 0;
            }
            if (m_wFL)
            {
                m_wFL.motorTorque = 0;
            }
        }
    }

    /// <summary>
    /// Initiates the brakes of the vehicle.
    /// </summary>
    /// <param name="amount">Normalized between 0 and 1. 1 = maximum.</param>
    public void Break(float amount = 1)
    {
        if (fuel <= fuelStartLevel / 2)
            return;

        amount = Mathf.Clamp01(Mathf.Abs(amount));

        m_tireScreechingSource.volume += SpeedPercentage * amount / 2;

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
        if (fuel <= fuelStartLevel / 2)
            return;

        if (direction != 0)
        {
            direction = Mathf.Sign(direction);
        }
        amount = Mathf.Clamp01(Mathf.Abs(amount));
        //Debug.Log("Steer: " + direction + " " + amount);

        
        float calculatedVolume = (Mathf.Abs(direction) * amount * SpeedPercentage / 2) / 3;
        m_tireScreechingSource.volume = transform.InverseTransformDirection(m_rb.velocity).x > 0.8f ? calculatedVolume : 0;

        if (m_wFR)
        {
            m_wFR.steerAngle = Mathf.MoveTowards(m_wFR.steerAngle, maxSteeringAngle * direction * amount, steeringResponse * Time.deltaTime);
        }
        if (m_wFL)
        {
            m_wFL.steerAngle = Mathf.MoveTowards(m_wFL.steerAngle, maxSteeringAngle * direction * amount, steeringResponse * Time.deltaTime);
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
        if (!m_hornSource.isPlaying)
        {
            m_hornSource.clip = m_horns[(int)playerIndex];
            m_hornSource.pitch = 1 + Random.Range(-0.075f, 0.075f);
            m_hornSource.Play();
        }
    }

    public void EngineSound()
    {
        if (fuel <= fuelStartLevel / 2) { 
            m_engineSource.volume = 0f;
            return;
        }

        m_engineSource.pitch = 0.5f + Mathf.Abs(SpeedPercentage) / 2f;
        m_engineSource.volume = 0.1f + (Mathf.Abs(SpeedPercentage) * 5f);
    }
}
