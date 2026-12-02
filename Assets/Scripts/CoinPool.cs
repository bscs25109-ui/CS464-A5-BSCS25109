
using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    public static CoinPool Instance { get; private set; }

    [SerializeField] Coin prefab;
    [SerializeField] int prewarm = 15;

    readonly Stack<Coin> free = new Stack<Coin>();
    readonly HashSet<Coin> pooled = new HashSet<Coin>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("There is more than one CoinPool in this scene.", this);
            return;
        }

        Instance = this;

        for (int i = 0; i < prewarm; i++)
        {
            Coin coin = Make();
            coin.gameObject.SetActive(false);

            free.Push(coin);
            pooled.Add(coin);
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    Coin Make()
    {
        if (prefab == null)
        {
            Debug.LogError("Coin Pool prefab is not assigned!", this);
            return null;
        }

        return Instantiate(prefab, transform);
    }

    public Coin Rent(Vector3 position)
    {
        Coin coin = free.Count > 0 ? free.Pop() : Make();

        if (coin == null)
            return null;

        pooled.Remove(coin);

        coin.transform.position = position;

        // Reset the original coin's upright rotation when reused.
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        coin.gameObject.SetActive(true);

        return coin;
    }

    public void Return(Coin coin)
    {
        if (coin == null || pooled.Contains(coin))
            return;

        coin.gameObject.SetActive(false);

        free.Push(coin);
        pooled.Add(coin);
    }
}
