using System;
using UnityEngine;

public class TileDeleter : MonoBehaviour
{
    [SerializeField] private float _distanceAfterTrigger = 25f;

    private TileMover _lastTriggeredTile;
    public event Action TileIsDeleteing;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TileMover tile = other.GetComponentInParent<TileMover>();

        if (tile == null || tile == _lastTriggeredTile)
            return;

        _lastTriggeredTile = tile;
        TileIsDeleteing?.Invoke();

        float speed = GameManager.Instance.GetCurrentTileSpeed();
        Destroy(tile.gameObject, _distanceAfterTrigger / speed);
    }
}
