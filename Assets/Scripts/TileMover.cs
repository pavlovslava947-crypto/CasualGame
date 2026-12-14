using UnityEngine;

public class TileMover : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _speed;
   
    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -1 * _speed);
    }

    public void IncreaseSpeed(float amount)
    {
        _speed *= amount;
    }
}
