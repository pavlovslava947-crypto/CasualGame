using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [SerializeField] private TileMover[] _tilePrefabs;
    [SerializeField] private TileDeleter _tileDeleter;
    [SerializeField] private Transform _tileSpawnPoint;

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
        int index = Random.Range(0, _tilePrefabs.Length);
        TileMover newTile = Instantiate(_tilePrefabs[index], _tileSpawnPoint);
        newTile.transform.position = _tileSpawnPoint.position;
    }
}
