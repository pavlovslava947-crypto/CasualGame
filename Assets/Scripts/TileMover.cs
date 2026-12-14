using UnityEngine;

public class TileMover : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    public float _speed;


    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -1 * _speed);
    }

    public float IncreaseSpeed(float amount)
    {
        float newSpeed = _speed *= amount;

        return newSpeed;
    }
}
