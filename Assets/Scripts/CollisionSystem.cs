using System;
using UnityEngine;

public class CollisionSystem : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(collision.gameObject.TryGetComponent<HealthSystem>(out var damageble))
            {
                damageble.Die();
            }
        }
    }
}
