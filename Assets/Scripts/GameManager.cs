using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private TileMover _mover;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
    }

    public void IncreaseTileSpeed(float speed)
    {
        _mover.IncreaseSpeed(speed);
    }
}
