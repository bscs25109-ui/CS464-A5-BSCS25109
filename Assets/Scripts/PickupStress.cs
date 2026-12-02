
using UnityEngine;

public class PickupStress : MonoBehaviour
{
    [SerializeField] Coin prefab;
    [SerializeField] float perSecond = 25f;
    [SerializeField] float lifetime = 0.5f;
    [SerializeField] float range = 4f;

    float acc;

    void Update()
    {
        acc += Time.deltaTime * perSecond;

        while (acc >= 1f)
        {
            acc -= 1f;

            Vector3 pos = transform.position + new Vector3(
                Random.Range(-range, range),
                0.6f,
                Random.Range(-range, range)
            );

            // BEFORE: Instantiate and Destroy
            Destroy(
                Instantiate(prefab, pos, Quaternion.identity).gameObject,
                lifetime
            );
        }
    }
}
