using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private InputAction _playerAction;

    private int _currentLine = 1;
    private float _direction;
    void OnEnable()
    {
        _playerAction.performed += OnButtonPerformed;
    }

    private void OnDisable()
    {
        _playerAction.performed -= OnButtonPerformed;
    }

    private void OnButtonPerformed(InputAction.CallbackContext context)
    {
        _direction = _playerAction.ReadValue<float>();

        if (_currentLine < 0 || _currentLine > 2) return;
        if (_direction >= 0.1f) _currentLine++;
        if( _direction <= 0.1f) _currentLine--;
    }

   
    void Update()
    {
        
    }
}
