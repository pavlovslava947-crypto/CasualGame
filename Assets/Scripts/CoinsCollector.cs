using System;
using UnityEngine;

public class CoinsCollector : MonoBehaviour
{
    public event Action<int> CoinsAmountChanged;
    private int Coins;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            Coins++;
            CoinsAmountChanged?.Invoke(Coins);
            Destroy(collision.gameObject);
        }
    }
}
