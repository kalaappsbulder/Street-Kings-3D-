using UnityEngine;

/// <summary>
/// Touch-friendly input state. Wire UI Button PointerDown/PointerUp events to
/// the public methods. The controller can also be driven by keyboard in Editor.
/// </summary>
public sealed class MobileDriveInput : MonoBehaviour
{
    public static MobileDriveInput Instance { get; private set; }

    public float Steering { get; private set; }
    public float Throttle { get; private set; }
    public float Brake { get; private set; }

    private bool leftHeld, rightHeld, throttleHeld, brakeHeld;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        Steering = Mathf.Clamp(Input.GetAxisRaw("Horizontal") +
            (rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f), -1f, 1f);
        Throttle = Mathf.Max(Input.GetAxisRaw("Vertical"), throttleHeld ? 1f : 0f);
#else
        Steering = (rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f);
        Throttle = throttleHeld ? 1f : 0f;
#endif
        Brake = brakeHeld ? 1f : 0f;
    }

    public void PressLeft() => leftHeld = true;
    public void ReleaseLeft() => leftHeld = false;
    public void PressRight() => rightHeld = true;
    public void ReleaseRight() => rightHeld = false;
    public void PressThrottle() => throttleHeld = true;
    public void ReleaseThrottle() => throttleHeld = false;
    public void PressBrake() => brakeHeld = true;
    public void ReleaseBrake() => brakeHeld = false;

    private void ResetInput()
    {
        leftHeld = rightHeld = throttleHeld = brakeHeld = false;
        Steering = Throttle = Brake = 0f;
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) ResetInput();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused) ResetInput();
    }

    private void OnDisable()
    {
        ResetInput();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
