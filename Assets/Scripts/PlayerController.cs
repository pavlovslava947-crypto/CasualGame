using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Collider2D _col;
    [SerializeField] private InputAction _moveAction;
    [SerializeField] private InputAction _jumpAction;
    [SerializeField] Transform[] _lines;
    [SerializeField] private float _movementSpeed = 30f;
    [SerializeField] private float _jumpForce = 4f;
    [SerializeField] private float _jumpColdown = 0.3f;

    private int _currentLine = 1;
    private float _direction;
    private bool _isGrounded;
    private Coroutine _corutine;
    void OnEnable()
    {
        _moveAction.Enable();
        _jumpAction.Enable();
        _moveAction.performed += OnMoveActionPerformed;
        _jumpAction.performed += OnJumpActionPerformed;
    }

    private void OnDisable()
    {
        _moveAction.Disable();
        _jumpAction.Disable();
        _moveAction.performed -= OnMoveActionPerformed;
        _jumpAction.performed -= OnJumpActionPerformed;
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
        if (_isGrounded) _rb.AddForce(Vector2.up * _jumpForce, ForceMode2D.Impulse);

        if (_corutine == null) _corutine = StartCoroutine(JumpColldown());
    }

    private IEnumerator JumpColldown()
    {
        if (_isGrounded)
        {
            _col.enabled = false;

            yield return new WaitForSeconds(_jumpColdown);

            _col.enabled = true;

            _corutine = null;
        }
    }


    void FixedUpdate()
    {
        if (_currentLine < 0 || _currentLine > _lines.Length - 1) return;

        float targetPosition = Mathf.MoveTowards(_rb.position.x, _lines[_currentLine].position.x, _movementSpeed * Time.fixedDeltaTime);
        _rb.position = new Vector2(targetPosition, _rb.position.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}
