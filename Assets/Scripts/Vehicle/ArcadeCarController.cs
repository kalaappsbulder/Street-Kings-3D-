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

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        mobileInput = FindObjectOfType<MobileDriveInput>();
        if (centerOfMass != null)
            body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    private void FixedUpdate()
    {
        if (!WheelsAssigned()) return;

        float steer = mobileInput != null ? mobileInput.Steering : Input.GetAxis("Horizontal");
        float throttle = mobileInput != null ? mobileInput.Throttle : Mathf.Clamp01(Input.GetAxis("Vertical"));
        float brake = mobileInput != null ? mobileInput.Brake : 0f;

        float speedKph = body.velocity.magnitude * 3.6f;
        float speedFactor = Mathf.Clamp01(1f - speedKph / maxSpeedKph);
        float torque = throttle * motorTorque * speedFactor;

        frontLeft.steerAngle = steer * maxSteerAngle;
        frontRight.steerAngle = steer * maxSteerAngle;
        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;

        float appliedBrake = brake * brakeTorque;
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
