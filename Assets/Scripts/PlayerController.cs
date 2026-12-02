//using System.Collections;
//using UnityEngine;

//public class PlayerController : MonoBehaviour
//{
//    [SerializeField] float moveForce = 10f;

//    Rigidbody rb;
//    Vector3 input;
//    float speedMultiplier = 1f;
//    Coroutine boost;

//    void Awake() => rb = GetComponent<Rigidbody>();

//    void Update()
//    {
//        // Update still runs at a time scale of 0, so guard the input while paused
//        if (PauseMenu.IsPaused) { input = Vector3.zero; return; }

//        float h = Input.GetAxis("Horizontal");
//        float v = Input.GetAxis("Vertical");
//        input = Vector3.ClampMagnitude(new Vector3(h, 0f, v), 1f);
//    }

//    void FixedUpdate() => rb.AddForce(input * moveForce * speedMultiplier);

//    public void BoostSpeed(float multiplier, float seconds)
//    {
//        if (boost != null) StopCoroutine(boost);
//        boost = StartCoroutine(Boost(multiplier, seconds));
//    }

//    IEnumerator Boost(float multiplier, float seconds)
//    {
//        speedMultiplier = multiplier;
//        yield return new WaitForSeconds(seconds);
//        speedMultiplier = 1f;
//        boost = null;
//    }
//}

using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveForce = 10f;
    [SerializeField] Transform cameraTransform;
    [SerializeField] float rotationSpeed = 12f;

    Rigidbody rb;
    Vector3 input;
    float speedMultiplier = 1f;
    Coroutine boost;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
        {
            input = Vector3.zero;
            return;
        }

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Keep movement on the ground
        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        // Move according to camera direction
        input = forward * v + right * h;

        input = Vector3.ClampMagnitude(input, 1f);
    }

    void FixedUpdate()
    {
        if (input != Vector3.zero)
        {
            // Rotate player towards movement direction
            Quaternion targetRotation = Quaternion.LookRotation(input);

            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }

        // Rigidbody movement
        rb.AddForce(input * moveForce * speedMultiplier);
    }

    public void BoostSpeed(float multiplier, float seconds)
    {
        if (boost != null)
        {
            StopCoroutine(boost);
        }

        boost = StartCoroutine(Boost(multiplier, seconds));
    }

    IEnumerator Boost(float multiplier, float seconds)
    {
        speedMultiplier = multiplier;

        yield return new WaitForSeconds(seconds);

        speedMultiplier = 1f;
        boost = null;
    }
}
