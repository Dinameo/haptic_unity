using UnityEngine;

public class RobotManualTest : MonoBehaviour
{
    public Transform joint1;
    public Transform joint2;
    public Transform joint3;

    [Range(-180,180)] public float theta1;
    [Range(-180,180)] public float theta2;
    [Range(-180,180)] public float theta3;

    Quaternion joint1Start;
    Quaternion joint2Start;
    Quaternion joint3Start;

    void Start()
    {
        joint1Start = joint1.localRotation;
        joint2Start = joint2.localRotation;
        joint3Start = joint3.localRotation;
    }

    void Update()
    {
        // Ví dụ axis:
        joint1.localRotation = joint1Start * Quaternion.Euler(0, 0, theta1);

        joint2.localRotation = joint2Start * Quaternion.Euler(0, 0, theta2);

        joint3.localRotation = joint3Start * Quaternion.Euler(0, 0, theta3);
    }
}