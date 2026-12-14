using UnityEngine;

public class TileMover : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    private float _speed;

    private void Start()
    {
        _speed = GameManager.Instance.IncreaseTileSpeed();
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -1 * _speed);
    }

    
}
