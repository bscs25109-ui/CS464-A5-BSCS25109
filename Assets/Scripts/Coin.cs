////using UnityEngine;

/////// <summary>
/////// One coin for every level. Pickup: score, sound on the SfxPlayer (it outlives the coin),
/////// a particle burst that destroys itself, then the coin goes.
/////// </summary>
////public class Coin : MonoBehaviour
////{
////    [SerializeField] protected int worth = 1;

////    protected virtual void Update() => transform.Rotate(0f, 90f * Time.deltaTime, 0f);

////    protected virtual void OnTriggerEnter(Collider other)
////    {
////        if (!other.CompareTag("Player")) return;

////        LevelController level = LevelController.Instance;
////        if (level != null)
////        {
////            if (level.IsOver) return;
////            level.AddScore(worth);
////        }

////        SfxPlayer.PlayPickup();
////        Fx.Pickup(transform.position);
////        Destroy(gameObject);
////    }
////}
//using UnityEngine;

///// <summary>
///// One coin for every level. Pickup: score, sound on the SfxPlayer (it outlives the coin),
///// a particle burst that destroys itself, then the coin goes.
///// </summary>
//public class Coin : MonoBehaviour
//{
//    [SerializeField] protected int worth = 1;
//    [SerializeField] protected float spinSpeed = 90f;

//    protected virtual void Start()
//    {
//        // Stands the coin upright if your 3D model is lying flat (e.g., a standard Unity Cylinder)
//        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
//    }

//    protected virtual void Update()
//    {
//        // Space.World ensures it spins cleanly like a coin regardless of its upright tilt
//        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
//    }

//    protected virtual void OnTriggerEnter(Collider other)
//    {
//        if (!other.CompareTag("Player")) return;

//        LevelController level = LevelController.Instance;
//        if (level != null)
//        {
//            if (level.IsOver) return;
//            level.AddScore(worth);
//        }

//        SfxPlayer.PlayPickup();
//        Fx.Pickup(transform.position);
//        Destroy(gameObject);
//    }
//}


using UnityEngine;

/// <summary>
/// One coin for every level.
/// Pickup: score, sound, particle burst, then return coin to pool.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] protected int worth = 1;
    [SerializeField] protected float spinSpeed = 90f;

    protected virtual void Start()
    {
        // Stand the coin upright.
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    protected virtual void Update()
    {
        // Rotate the coin.
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        LevelController level = LevelController.Instance;

        if (level != null)
        {
            if (level.IsOver) return;

            level.AddScore(worth);
        }

        SfxPlayer.PlayPickup();
        Fx.Pickup(transform.position);

        // Return the coin to the pool instead of destroying it.
        if (CoinPool.Instance != null)
        {
            CoinPool.Instance.Return(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
