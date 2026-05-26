using NUnit.Framework;
using UnityEngine;

public class CollisionDetect : MonoBehaviour
{
    public static bool isTouching = false;
    Renderer rd;
    Color originalColor;
    Color originalCollisionColor;
    Collider toolCollider;
    // Độ cứng
    public float stiffness = 100f;
    public float forceScale = 0.1f;
    public TMPro.TextMeshProUGUI forceText;
    void Start()
    {
        rd = GetComponent<Renderer>();
        originalColor = rd.material.color;
        toolCollider = GetComponent<Collider>();
    }
    private void OnCollisionStay(Collision other)
    {
        rd.material.color = Color.red;

        Collider otherCollider = other.collider;

        if (isTouching == false)
        {
            isTouching = true;

            originalCollisionColor =
                otherCollider.GetComponent<Renderer>().material.color;
        }

        otherCollider.GetComponent<Renderer>().material.color =
            Color.blue;

        Vector3 direction;

        float distance;

        bool isOverlapping =
            Physics.ComputePenetration(
                toolCollider,
                transform.position,
                transform.rotation,

                otherCollider,
                otherCollider.transform.position,
                otherCollider.transform.rotation,

                out direction,
                out distance
            );

        if (isOverlapping)
        {
            Vector3 force =
                direction * distance * stiffness;

            Debug.DrawRay(
                transform.position,
                force * forceScale,
                Color.green
            );

            float forceMagnitude =
                force.magnitude;

            forceText.text =
                $"Force: {forceMagnitude:F2} N";
        }
    }

    private void OnCollisionExit(Collision other)
    {
        rd.material.color = originalColor;

        isTouching = false;

        other.collider.GetComponent<Renderer>().material.color =
            originalCollisionColor;

        forceText.text = "Force: 0 N";
    }
}