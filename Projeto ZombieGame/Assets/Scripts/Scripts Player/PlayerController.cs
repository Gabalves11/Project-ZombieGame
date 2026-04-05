using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float maxSpeed = 10f;

    [SerializeField] private float accelerationFactor = 5f;
    [SerializeField] private float decelerationFactor = 10f;

    [SerializeField] private float gravity = -9.81f;

    [Header("Dash")]
    [SerializeField] private float dashCooldown = 1.5f;
    [SerializeField] private float dashTime = 0.2f;
    [SerializeField] private float dashSpeed = 20f;

    private bool _canDash = true;
    private bool _isDashing;
    private bool _dashInput;

    private Vector3 _velocity;
    private float _currentSpeed;

    private InputSystem_Actions _playerInputActions;
    private Vector3 _input;
    private CharacterController _characterController;

    private void Awake()
    {
        _playerInputActions = new InputSystem_Actions();
        _characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _playerInputActions.Player.Enable();
    }

    private void OnDisable()
    {
        _playerInputActions.Player.Disable();
    }

    private void Update()
    {
        ApplyGravity();
        GatherInput();
        CalculateSpeed();
        Move();

        if (_dashInput && _canDash)
        {
            StartCoroutine(Dash());
        }
    }

    private void ApplyGravity()
    {
        if (_characterController.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }

        _velocity.y += gravity * Time.deltaTime;
    }

    private IEnumerator Dash()
    {
        _canDash = false;
        _isDashing = true;

        yield return new WaitForSeconds(dashTime);

        _isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        _canDash = true;
    }

    private void CalculateSpeed()
    {
        if (_input == Vector3.zero && _currentSpeed > 0)
        {
            _currentSpeed -= decelerationFactor * Time.deltaTime;
        }
        else if (_input != Vector3.zero && _currentSpeed < maxSpeed)
        {
            _currentSpeed += accelerationFactor * Time.deltaTime;
        }

        _currentSpeed = Mathf.Clamp(_currentSpeed, 0, maxSpeed);
    }

    private void Move()
    {
        // Rotaciona input para isométrico
        Matrix4x4 isometricMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, 45, 0));
        Vector3 moveDirection = isometricMatrix.MultiplyPoint3x4(_input).normalized;

        if (_isDashing)
        {
            _characterController.Move(moveDirection * dashSpeed * Time.deltaTime);
            return;
        }

        Vector3 finalMove = moveDirection * _currentSpeed + Vector3.up * _velocity.y;

        _characterController.Move(finalMove * Time.deltaTime);
    }

    private void GatherInput()
    {
        Vector2 input = _playerInputActions.Player.Move.ReadValue<Vector2>();
        _input = new Vector3(input.x, 0, input.y);
        _dashInput = _playerInputActions.Player.Sprint.IsPressed();
    }
}