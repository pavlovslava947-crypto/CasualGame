using System;
using UnityEngine;

public class TileDeleter : MonoBehaviour
{
    public event Action TileIsDeleteing;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            TileIsDeleteing?.Invoke();
            Destroy(collision.gameObject);
        }
    }
}
