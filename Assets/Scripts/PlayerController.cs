using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _col;
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private InputAction _jumpAction;
    [SerializeField] private InputAction _pauseAction;
    [SerializeField] Transform[] _lines;
    [SerializeField] private float _movementSpeed = 30f;
    [SerializeField] private float _jumpColdown = 0.3f;

    private int _currentLine = 1;
    private float _direction;
    private bool _isJumping;
    private Coroutine _corutine;

    public event Action EscKeyPerformed;

    void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _pauseAction.Enable();

        _moveAction.performed += OnMoveActionPerformed;
        _jumpAction.performed += OnJumpActionPerformed;
        _pauseAction.performed += OnEscKey;
    }

    private void OnDestroy()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _pauseAction.Disable();

        _moveAction.performed -= OnMoveActionPerformed;
        _jumpAction.performed -= OnJumpActionPerformed;
        _pauseAction.performed -= OnEscKey;
    }

    private void OnMoveActionPerformed(InputAction.CallbackContext context)
    {
        _direction = _moveAction.ReadValue<float>();

        if (_direction >= 0.1f) _currentLine++;
        if (_direction <= -0.1f) _currentLine--;

        _currentLine = Mathf.Clamp(_currentLine, 0, _lines.Length - 1);
    }

    private void OnJumpActionPerformed(InputAction.CallbackContext context)
    {
        if (_isJumping) return;

        if (_corutine == null) _corutine = StartCoroutine(JumpColldown());
    }

    private void OnEscKey(InputAction.CallbackContext context)
    {
        EscKeyPerformed?.Invoke();
    }

    private IEnumerator JumpColldown()
    {
        if (!_isJumping)
        {
            _col.enabled = false;
            transform.localScale = new Vector2(0.4f, 0.4f);
            _isJumping = true;

            yield return new WaitForSeconds(_jumpColdown);

            _col.enabled = true;
            transform.localScale = new Vector2(0.3f, 0.3f);
            _isJumping = false;

            _corutine = null;
        }
    }


    void FixedUpdate()
    {
        if (_currentLine < 0 || _currentLine > _lines.Length - 1) return;

        float targetPosition = Mathf.MoveTowards(_rb.position.x, _lines[_currentLine].position.x, _movementSpeed * Time.fixedDeltaTime);
        _rb.position = new Vector2(targetPosition, _rb.position.y);
    }
}
