using System;
using Unity.VisualScripting;
using UnityEngine;

public class TileDeleter : MonoBehaviour
{
    private float _deleateSpeed;
    public event Action TileIsDeleteing;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            TileIsDeleteing?.Invoke();

            _deleateSpeed = GameManager.Instance.GetCurrentTileSpeed() * 4;
            Debug.Log(_deleateSpeed);
            Destroy(other.gameObject, _deleateSpeed);
        }
    }
}
