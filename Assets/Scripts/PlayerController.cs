using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static float EPSILON = 0.01f;
    private static int GROUND_MAX_TIME = 50;

    [SerializeField] float jumpForce = 5f;
    [SerializeField] float moveForce = 20f;
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float lookXSpeed = 2f;
    [SerializeField] GameObject _prefabProjectile;

    InputAction _moveInput;
    InputAction _lookInput;
    InputAction _jumpInput;
    InputAction _interactInput;
    Animator _animator;

    Vector2 _move;
    Vector2 _look;

    public Rigidbody Body { get; private set; }
    Vector3 _localVelocity;
    Vector2 _animMove;

    int _groundTime = 0;
    [SerializeField] string currentAnimationName = "Idle";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
        _animator = GetComponent<Animator>();
        _moveInput = InputSystem.actions.FindAction("Move");
        _lookInput = InputSystem.actions.FindAction("Look");
        _jumpInput = InputSystem.actions.FindAction("Jump");
        _interactInput = InputSystem.actions.FindAction("Interact");
        _moveInput.performed += ListenToMovement;
        _moveInput.canceled += ListenToZeroMovement;
        _jumpInput.performed += ListenToJump;
        _interactInput.performed += Fire;
    }

    private void Start()
    {
        // Lock the cursor and Hide it
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    // Input Listener Functions (actual functions to be able to unregister them)
    void ListenToMovement(InputAction.CallbackContext ctx)
    {
        _move = ctx.ReadValue<Vector2>();
    }
    void ListenToZeroMovement(InputAction.CallbackContext ctx)
    {
        _move = Vector2.zero;
    }

    void ListenToJump(InputAction.CallbackContext ctx)
    {
        TryJump();
    }

    void Fire(InputAction.CallbackContext ctx)
    {
        GameObject d = Instantiate(_prefabProjectile, transform.position + 2 * transform.forward, transform.rotation);
        Destroy(d, 5f);
    }

    private void Update()
    {

        Vector3 moveDirection = _move.y > EPSILON ? new(0, 0, _move.y) : new(_move.x, 0, 0);
        if (moveDirection.magnitude > EPSILON)
        {
            Body.AddRelativeForce(Body.mass * moveForce * 50 * Time.deltaTime * moveDirection.normalized);
        }

        Vector3 horizontalVelocity = new(Body.linearVelocity.x, 0, Body.linearVelocity.z);

        float maxDesiredSpeed = Mathf.Clamp01(moveDirection.magnitude) * maxSpeed;

        if (moveDirection.magnitude > EPSILON && horizontalVelocity.magnitude > maxDesiredSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxDesiredSpeed;
            Body.linearVelocity = new(horizontalVelocity.x, Body.linearVelocity.y, horizontalVelocity.z);
        }

        // Send data to animator
        _localVelocity = transform.InverseTransformDirection(horizontalVelocity);
        _animMove = new Vector2(_localVelocity.x, _localVelocity.z) / maxSpeed;
        float xSpeed = Mathf.Sqrt(Mathf.Abs(_animMove.x));
        float zSpeed = Mathf.Sqrt(Mathf.Abs(_animMove.y));
        _animator.SetFloat("XSpeed", xSpeed);
        _animator.SetFloat("ZSpeed", zSpeed);
        _animator.SetFloat("XSpeed2", xSpeed * 2);
        _animator.SetFloat("ZSpeed2", zSpeed * 2);

        CheckAnimation();

        Vector2 tmp = _lookInput.ReadValue<Vector2>();
        tmp = new(Mathf.Clamp(tmp.x, -2f, 2f), Mathf.Clamp(tmp.y, -2f, 2f));
        _look += 50 * Time.deltaTime * tmp;
        transform.localRotation = Quaternion.Euler(0, _look.x * lookXSpeed, 0);
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (_groundTime < GROUND_MAX_TIME && Mathf.Abs(Body.linearVelocity.y) < EPSILON && Physics.Raycast(transform.position + EPSILON * Vector3.up, Vector3.down, 2f))
        {
            _groundTime++;
        }
    }

    private bool IsGrounded()
    {
        return _groundTime >= GROUND_MAX_TIME;
    }

    void TryJump()
    {
        if (IsGrounded())
        {
            _groundTime = 0;
            ChangeAnimation("jump", 0.05f);
            Body.AddForce(Body.mass * jumpForce * Vector3.up, ForceMode.Impulse);
        }
    }

    private void CheckAnimation()
    {
        if (currentAnimationName == "jump") return;

        float xSpeed = _animator.GetFloat("XSpeed");
        float zSpeed = _animator.GetFloat("ZSpeed");

        Vector3 animationFriendlyLocalVelocity = new(xSpeed, 0, zSpeed);
        if (animationFriendlyLocalVelocity.magnitude > EPSILON)
        {
            if (zSpeed >= xSpeed)
            {
                if (zSpeed > 0.8f)
                {
                    ChangeAnimation("running");
                } else
                {
                    ChangeAnimation("walking");
                }
                return;
            }
            else if (_animMove.x > EPSILON)
            {
                if (xSpeed > 0.8f)
                {
                    ChangeAnimation("right strafe");
                }
                else
                {
                    ChangeAnimation("right strafe walking");
                }
                return;
            }
            else if (_animMove.x < -EPSILON)
            {
                if (xSpeed > 0.8f)
                {
                    ChangeAnimation("left strafe");
                }
                else
                {
                    ChangeAnimation("left strafe walking");
                }
                return;
            }
        }
        ChangeAnimation("idle", 0.1f);
    }
    
    public void ChangeAnimation(string animationName, float fadeDuration = 0.15f, float time = 0)
    {
        if (currentAnimationName == animationName) return;
        if (time > 0) StartCoroutine(Wait());
        else Change();

        IEnumerator Wait()
        {
            yield return new WaitForSeconds(time - fadeDuration);
            Change();
        }

        void Change()
        {
            if (currentAnimationName == animationName) return;
            currentAnimationName = animationName;

            if (currentAnimationName == "")
                CheckAnimation();
            else
                _animator.CrossFadeInFixedTime(
                    animationName,
                    fadeDuration,
                    0,
                    0f
                );
        }
    }

    private void OnTriggerEnter(Collider other)
    {

    }

    private void OnTriggerExit(Collider other)
    {
        this._groundTime = 0;
    }

    private void OnTriggerStay(Collider other)
    {
        this._groundTime++;
    }

    private void OnEnable()
    {
        _moveInput.Enable();
        _lookInput.Enable();
        _jumpInput.Enable();
    }

    private void OnDisable()
    {
        _moveInput.Disable();
        _lookInput.Disable();
        _jumpInput.Disable();
    }

    private void OnDestroy()
    {
        _moveInput.performed -= ListenToMovement;
        _moveInput.canceled -= ListenToZeroMovement;
        _jumpInput.performed -= ListenToJump;
        _interactInput.performed -= Fire;
    }
}
