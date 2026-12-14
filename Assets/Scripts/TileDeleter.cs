using System;
using Unity.VisualScripting;
using UnityEngine;

public class TileDeleter : MonoBehaviour
{
    public event Action TileIsDeleteing;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            TileIsDeleteing?.Invoke();
            Destroy(other.gameObject);
        }
    }
}
