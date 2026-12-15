using System;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [SerializeField] private TileMover[] _tilePrefabs;
    [SerializeField] private TileDeleter _tileDeleter;
    [SerializeField] private Transform _tileSpawnPoint;

    public event Action<TileMover> SpawnTile;

    private void OnEnable()
    {
        _tileDeleter.TileIsDeleteing += OnDeleteTile;
    }

    private void OnDisable()
    {
        _tileDeleter.TileIsDeleteing -= OnDeleteTile;
    }

    private void OnDeleteTile()
    {
        Spawn();
    }

    private void Spawn()
    {
        int index = UnityEngine.Random.Range(0, _tilePrefabs.Length);
        TileMover newTile = Instantiate(_tilePrefabs[index], _tileSpawnPoint.position, Quaternion.identity);
        newTile.transform.position = _tileSpawnPoint.position;

        SpawnTile?.Invoke(newTile);
    }
}
