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

    public float IncreaseTileSpeed(float speed)
    {
       float newSpeed = _mover.IncreaseSpeed(speed);

        return newSpeed;
    }
}
