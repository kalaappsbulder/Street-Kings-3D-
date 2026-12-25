using UnityEngine;

/// <summary>
/// Basic WheelCollider-based vehicle controller prototype.
/// Requires four WheelColliders assigned in the Inspector and a Rigidbody.
/// This is a starter driving system, not a tuned production vehicle model.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public sealed class ArcadeCarController : MonoBehaviour
{
    [Header("Wheel colliders")]
    [SerializeField] private WheelCollider frontLeft;
    [SerializeField] private WheelCollider frontRight;
    [SerializeField] private WheelCollider rearLeft;
    [SerializeField] private WheelCollider rearRight;

    [Header("Driving")]
    [SerializeField, Min(0f)] private float motorTorque = 1500f;
    [SerializeField, Min(0f)] private float brakeTorque = 3000f;
    [SerializeField, Range(0f, 45f)] private float maxSteerAngle = 28f;
    [SerializeField, Min(1f)] private float maxSpeedKph = 160f;
    [SerializeField] private Transform centerOfMass;

    private Rigidbody body;
    private MobileDriveInput mobileInput;
    private bool missingWheelWarningShown;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        mobileInput = FindObjectOfType<MobileDriveInput>();
        body.interpolation = RigidbodyInterpolation.Interpolate;

        if (centerOfMass != null)
            body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    private void FixedUpdate()
    {
        if (!WheelsAssigned())
        {
            if (!missingWheelWarningShown)
            {
                Debug.LogError("ArcadeCarController: assign all four WheelColliders in the Inspector.", this);
                missingWheelWarningShown = true;
            }
            return;
        }

        float steer = mobileInput != null ? mobileInput.Steering : Input.GetAxis("Horizontal");
        float verticalInput = mobileInput != null ? mobileInput.Throttle : Input.GetAxis("Vertical");
        float throttle = Mathf.Clamp01(verticalInput);
        float brake = mobileInput != null
            ? Mathf.Max(mobileInput.Brake, Mathf.Clamp01(-verticalInput))
            : Mathf.Clamp01(-verticalInput);

        steer = Mathf.Clamp(steer, -1f, 1f);
        throttle = Mathf.Clamp01(throttle);
        brake = Mathf.Clamp01(brake);

        // The brake pedal also acts as reverse once the car is almost stopped.
        // At speed it remains a conventional brake, avoiding sudden direction flips.
        float forwardSpeedKph = Vector3.Dot(body.velocity, transform.forward) * 3.6f;
        bool reverseRequested = brake > 0.05f && Mathf.Abs(forwardSpeedKph) < 2f;
        float driveInput = reverseRequested ? -brake : throttle;
        float speedKph = body.velocity.magnitude * 3.6f;
        float speedFactor = Mathf.Clamp01(1f - speedKph / Mathf.Max(1f, maxSpeedKph));
        float torque = driveInput * motorTorque * speedFactor;

        frontLeft.steerAngle = steer * maxSteerAngle;
        frontRight.steerAngle = steer * maxSteerAngle;
        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;

        float appliedBrake = reverseRequested ? 0f : brake * brakeTorque;
        frontLeft.brakeTorque = appliedBrake;
        frontRight.brakeTorque = appliedBrake;
        rearLeft.brakeTorque = appliedBrake;
        rearRight.brakeTorque = appliedBrake;
    }

    private bool WheelsAssigned()
    {
        return frontLeft != null && frontRight != null &&
               rearLeft != null && rearRight != null;
    }
}
