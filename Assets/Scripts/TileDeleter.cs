using System;
using Unity.VisualScripting;
using UnityEngine;

public class TileDeleter : MonoBehaviour
{
    [SerializeField] private float _deleateSpeed;
    [SerializeField] private float _tilesSpeedMultiplier;
    public event Action TileIsDeleteing;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ground"))
        {
            TileIsDeleteing?.Invoke();
            GameManager.Instance.IncreaseTileSpeed(_tilesSpeedMultiplier);
            Destroy(other.gameObject, _deleateSpeed);
        }
    }
}
