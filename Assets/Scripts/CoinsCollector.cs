using System;
using UnityEngine;

public class CoinsCollector : MonoBehaviour
{
    public event Action<int> CoinsAmountChanged;
    private int _coins;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            AudioController.Instance.PlaySound("CoinSound");

            _coins++;
            CoinsAmountChanged?.Invoke(_coins);
            Destroy(collision.gameObject);
        }
    }
}
