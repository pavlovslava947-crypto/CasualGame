using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private TileMover _mover;
    [SerializeField] private float _currentTileSpeed = 5f;
    [SerializeField] private float _tileMultiplier = 1.2f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
    }

    public float IncreaseTileSpeed()
    {
       float newSpeed = _currentTileSpeed *= _tileMultiplier;

        _currentTileSpeed = newSpeed;

        return newSpeed;
    }

    public float GetCurrentTileSpeed()
    {
        return _currentTileSpeed;
    }
}
