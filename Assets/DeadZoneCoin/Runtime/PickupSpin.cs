
using UnityEngine;

public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 180f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f;
    [SerializeField] float bobPhase;

    Vector3 basePosition;
    float spinAngle;

    void Start()
    {
        if (visual == null)
        {
            Debug.LogError("Visual is not assigned on " + gameObject.name);
            enabled = false;
            return;
        }

        basePosition = visual.localPosition;
    }

    public void SetPhase(float radians)
    {
        bobPhase = radians;
    }

    void Update()
    {
        spinAngle += degreesPerSecond * Time.deltaTime;

        // Keep the coin upright and spin around the vertical axis
        visual.localRotation = Quaternion.Euler(90f, spinAngle, 0f);

        // Bob up and down
        float bob = Mathf.Sin(
            Time.time * bobSpeed * 2f * Mathf.PI + bobPhase
        ) * bobHeight;

        visual.localPosition =
            basePosition + new Vector3(0f, bob, 0f);
    }
    public void SetVisual(Transform target)
    {
        visual = target;

        if (visual != null)
        {
            basePosition = visual.localPosition;
        }
    }
}
