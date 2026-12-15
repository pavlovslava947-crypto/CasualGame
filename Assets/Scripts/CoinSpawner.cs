using System.Collections;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private TileSpawner _tileSpawner;
    [SerializeField] private GameObject _coinPrefab;
    [SerializeField] private int _coinsAmount;
    [SerializeField] private float _radius = 1f;
    [SerializeField] private LayerMask _letMask;

    private Collider2D[] _lets;
    private GameObject _currentCoin;
    private float[] _linesX = new float[3] { -0.250f, 0f, 0.250f };

    private void Start()
    {
        _tileSpawner.SpawnTile += OnTileSpawn;
    }

    private void OnDisable()
    {
        _tileSpawner.SpawnTile -= OnTileSpawn;
    }

    private void OnTileSpawn(TileMover currentTile)
    {
        Spawn(currentTile);
    }

    private void Spawn(TileMover tile)
    {
        for (int i = 0; i < _coinsAmount; i++)
        {
            Vector2 newSpawnPos = GetSpawnPos();

            GameObject coinInstance = Instantiate(_coinPrefab, tile.transform);
            coinInstance.transform.localPosition = newSpawnPos;
            coinInstance.transform.localScale = new Vector2(0.08897443f, 0.05024865f);

            CheckLet(coinInstance);
        }
    }

    private void CheckLet(GameObject coin)
    {
        _lets = Physics2D.OverlapCircleAll(coin.transform.position, _radius, _letMask);

        _currentCoin = coin;

        if (_lets.Length > 0)
        {
            Destroy(coin.gameObject);
        }
    }

    private Vector2 GetSpawnPos()
    {
        int posX = Random.Range(0, _linesX.Length);
        float posY = Random.Range(-0.5f, 0.5f);

        Vector2 spawnPos = new Vector2(_linesX[posX], posY);

        return spawnPos;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
