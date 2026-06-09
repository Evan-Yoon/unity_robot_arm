using UnityEngine;

public class RobotArmMouseController : MonoBehaviour
{
    [Header("Joints")]
    public Transform basePivot;
    public Transform shoulderPivot;
    public Transform elbowPivot;
    public Transform wristPivot;
    public Transform leftGripper;
    public Transform rightGripper;

    [Header("Sensitivity")]
    public float rotateSensitivity = 2f;
    public float scrollSensitivity = 30f;
    public float gripperOpenDistance = 0.15f;

    private bool gripperOpen = false;

    private Quaternion initBase;
    private Quaternion initShoulder;
    private Quaternion initElbow;
    private Quaternion initWrist;
    private Vector3 initLeftGripperPos;
    private Vector3 initRightGripperPos;

    void Start()
    {
        initBase            = basePivot.localRotation;
        initShoulder        = shoulderPivot.localRotation;
        initElbow           = elbowPivot.localRotation;
        initWrist           = wristPivot.localRotation;
        initLeftGripperPos  = leftGripper.localPosition;
        initRightGripperPos = rightGripper.localPosition;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        float scroll  = Input.GetAxis("Mouse ScrollWheel");

        // Left drag: base (Y) + shoulder (X)
        if (Input.GetMouseButton(0))
        {
            basePivot.Rotate(Vector3.up,   mouseX * rotateSensitivity, Space.World);
            shoulderPivot.Rotate(Vector3.right, -mouseY * rotateSensitivity, Space.Self);
        }

        // Scroll wheel: elbow (X)
        if (Mathf.Abs(scroll) > 0.001f)
        {
            elbowPivot.Rotate(Vector3.right, -scroll * scrollSensitivity, Space.Self);
        }

        // Right drag: wrist (Y)
        if (Input.GetMouseButton(1))
        {
            wristPivot.Rotate(Vector3.up, mouseX * rotateSensitivity, Space.Self);
        }

        // Space: toggle gripper close/open (default = open, Space = close inward)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            gripperOpen = !gripperOpen;
            float offset = gripperOpen ? gripperOpenDistance : 0f;
            leftGripper.localPosition  = initLeftGripperPos  + Vector3.right * offset;
            rightGripper.localPosition = initRightGripperPos + Vector3.left  * offset;
        }

        // R: reset all joints
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetArm();
        }
    }

    void ResetArm()
    {
        basePivot.localRotation      = initBase;
        shoulderPivot.localRotation  = initShoulder;
        elbowPivot.localRotation     = initElbow;
        wristPivot.localRotation     = initWrist;
        leftGripper.localPosition    = initLeftGripperPos;
        rightGripper.localPosition   = initRightGripperPos;
        gripperOpen = false;
    }
}
