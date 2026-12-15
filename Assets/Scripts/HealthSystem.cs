using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public event Action PlayerDie;
    [SerializeField] private float _deathSpeed;

    public void Die()
    {
        PlayerDie?.Invoke();
        Destroy(gameObject, _deathSpeed);
    }
   
}
