
using UnityEngine;

public class FlickerLamp : MonoBehaviour
{
    [SerializeField] Light lamp;

    [SerializeField] float baseIntensity = 2.5f;
    [SerializeField] float amount = 0.4f;
    [SerializeField] float speed = 2.5f;

    float seed;

    void Awake()
    {
        seed = Random.value * 100f;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(
            seed,
            Time.time * speed
        ) * 2f - 1f;

        lamp.intensity = baseIntensity + noise * amount;
    }
}
