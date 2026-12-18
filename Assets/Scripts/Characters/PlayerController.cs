using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player character specialized logic and overrides, based on character code
/// </summary>
public class PlayerController : CharacterBase
{
    // Events
    [Header("Event Channels (Input)")]
    [SerializeField] private VoidEventChannelSO _onDeathChannel;
    [SerializeField] private int _onDeathChannelId;
    public int ScoreChannelId;

    // Inputs
    InputAction _moveInput;
    InputAction _lookInput;
    InputAction _jumpInput;
    InputAction _crouchInput;
    CapsuleCollider _capsuleCollider;

    private Vector3 previousTrainPosition;
    private Quaternion previousTrainRotation;

    /// <summary>
    /// Die coroutine to avoid dying twice from different sources (because we add a delay before dying)
    /// </summary>
    private Coroutine DieCoroutine;

    /// <summary>
    /// Player score
    /// </summary>
    public int Score { get; set; }

    protected override void Awake()
    {
        base.Awake();
        //_animator = GetComponent<Animator>();
        _moveInput = InputSystem.actions.FindAction("Move");
        _lookInput = InputSystem.actions.FindAction("Look");
        _jumpInput = InputSystem.actions.FindAction("Jump");
        _crouchInput = InputSystem.actions.FindAction("Crouch");
        _moveInput.performed += ListenToMovement;
        _moveInput.canceled += ListenToZeroMovement;
        _jumpInput.performed += ListenToJump;
        _crouchInput.performed += Crouch;
    }

    protected override void Start()
    {
        base.Start();
        // Lock the cursor and Hide it
        this._fell = false;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        TryGetComponent<CapsuleCollider>(out _capsuleCollider);
        SetCrouching(false);
    }

    /// <summary>
    /// Input Listener Functions (actual functions to be able to unregister them)
    /// </summary>
    /// <param name="ctx"></param>
    void ListenToMovement(InputAction.CallbackContext ctx)
    {
        _move = IsCrouching ? Vector2.zero : ctx.ReadValue<Vector2>();
    }
    /// <summary>
    /// Input Listener Functions (actual functions to be able to unregister them)
    /// </summary>
    /// <param name="ctx"></param>
    void ListenToZeroMovement(InputAction.CallbackContext ctx)
    {
        _move = Vector2.zero;
    }

    /// <summary>
    /// Input Listener Functions (actual functions to be able to unregister them)
    /// </summary>
    /// <param name="ctx"></param>
    void ListenToJump(InputAction.CallbackContext ctx)
    {
        TryJump();
    }

    /// <summary>
    /// Input Listener Functions (actual functions to be able to unregister them)
    /// </summary>
    /// <param name="ctx"></param>
    void Crouch(InputAction.CallbackContext ctx)
    {
        if (!IsJumping)
        {
            Camera camera = GetComponentInChildren<Camera>();
            if (camera != null)
            {
                if (IsCrouching)
                {
                    SetCrouching(false);
                    camera.transform.parent.SetLocalPositionAndRotation(new Vector3(0, 2.21f, -2.75f), Quaternion.Euler(14.14f, 0, 0));
                }
                else
                {
                    SetCrouching(true);
                    camera.transform.parent.SetLocalPositionAndRotation(new Vector3(0, 10, -0.5f), Quaternion.Euler(75, 0, 0));
                }
            }
        }
    }

    protected override void Update()
    {
        base.Update();

        if (!_fell)
        {
            Vector2 tmp = _lookInput.ReadValue<Vector2>();
            tmp = new(Mathf.Clamp(tmp.x, -2f, 2f), Mathf.Clamp(-tmp.y, -2f, 2f));
            _look += 50 * Time.deltaTime * tmp;

            Camera camera;
            if (!IsCrouching && (camera = GetComponentInChildren<Camera>()) != null)
            {
                camera.transform.parent.localRotation = Quaternion.Euler(Mathf.Clamp(_look.y * lookYSpeed, -80f, 80f), 0, 0);
            }
        }
    }

    public override void UpdateTrainPosition()
    {
        if (CurrentTrain == null) return;

        Vector3 playerOffset = transform.position - previousTrainPosition;
        Quaternion rotationDelta = CurrentTrain.transform.rotation * Quaternion.Inverse(previousTrainRotation);

        transform.position = CurrentTrain.transform.position + rotationDelta * playerOffset;

        previousTrainPosition = CurrentTrain.transform.position;
        previousTrainRotation = CurrentTrain.transform.rotation;
    }

    public override void AttachToTrain(TrainController train)
    {
        base.AttachToTrain(train);
        previousTrainPosition = train.transform.position;
        previousTrainRotation = train.transform.rotation;
    }

    /// <summary>
    /// Crouches/Un-crouches player
    /// </summary>
    /// <param name="crouching"></param>
    private void SetCrouching(bool crouching)
    {
        IsCrouching = crouching;
        characterAnimation.Play(crouching ? "fall down" : "kick up", 0.1f);
        this._capsuleCollider.direction = crouching ? 2 : 1;
        this._capsuleCollider.center = new Vector3(0, crouching ? 0.5f : 1, 0);
    }

    /// <summary>
    /// Die coroutine started after a delay
    /// </summary>
    /// <param name="delay">delay before starting the function</param>
    /// <returns></returns>
    IEnumerator Die(float delay)
    {
        yield return new WaitForSeconds(delay);
        _onDeathChannel.RaisedEvent(_onDeathChannelId);
    }

    /// <summary>
    /// Changes the camera lock target gradually
    /// </summary>
    /// <param name="obj">The new object to attach the camera pole to</param>
    /// <param name="targetPos">Position coords of the camera relative to the new object</param>
    /// <param name="targetRota">Rotation coords of the camera relative to the new object</param>
    /// <param name="duration">Smooth camera transition duration</param>
    /// <returns></returns>
    private IEnumerator MoveCameraToObject(Transform obj, Vector3 targetPos, Quaternion targetRota, float duration)
    {
        Camera camera = GetComponentInChildren<Camera>();
        Transform cameraPivot = camera.transform.parent;

        cameraPivot.parent = obj;

        cameraPivot.GetLocalPositionAndRotation(out Vector3 startPosition, out Quaternion startRotation);

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.SmoothStep(0, 1, elapsed / duration);
            
            cameraPivot.SetLocalPositionAndRotation(
                Vector3.Lerp(startPosition, targetPos, t),
                Quaternion.Slerp(startRotation, targetRota, t)
            );

            yield return null;
        }

        cameraPivot.SetLocalPositionAndRotation(targetPos, targetRota);
    }

    /// <summary>
    /// Handles the collistion with the side of a train (player fell)
    /// </summary>
    /// <param name="contact"></param>
    protected override void HandleSideCollision(ContactPoint contact)
    {
        base.HandleSideCollision(contact);
        if (DieCoroutine != null)
        {
            StopCoroutine(DieCoroutine);
        }
        DieCoroutine = StartCoroutine(Die(10f));
    }

    protected override void HandleTerrainCollision()
    {
        base.HandleTerrainCollision();
        GameObject d = Instantiate(_prefabBlood, transform.position + 0.1f * Vector3.up, Quaternion.Euler(90, 0, 0));
        Destroy(d, 5f);
        // Add a force to keep train speed inertia even when removing parenting of objects
        TrainController train = _fellFromTrain == null ? GameManager.Instance.Trains[0] : _fellFromTrain;
        TakeKnockback(-train.transform.forward, 8000);
        this._fell = true;
        StartCoroutine(MoveCameraToObject(train.transform, new Vector3(10f, 60f, 100f), Quaternion.Euler(70, 0, -90), 0.8f));
        body.constraints = RigidbodyConstraints.None;
        if (DieCoroutine != null)
        {
            StopCoroutine(DieCoroutine);
        }
        DieCoroutine = StartCoroutine(Die(3f));
    }

    protected override void HandleBridgeCollision(Collider collider, BridgeObstacle obstacle)
    {
        base.HandleBridgeCollision(collider, obstacle);
        Vector3 hitPos = collider.ClosestPointOnBounds(transform.position) + new Vector3(0, 3, 0);
        GameObject d = Instantiate(_prefabBlood, hitPos, Quaternion.identity);
        Destroy(d, 5f);
        StartCoroutine(MoveCameraToObject(obstacle.transform.parent, new Vector3(4.81f, 2.12f, 2.86f), Quaternion.Euler(20.1f, -100, -100), 1));
        body.constraints = RigidbodyConstraints.None;
        body.angularVelocity = Vector3.zero;
        this._fell = true;
        if (DieCoroutine != null)
        {
            StopCoroutine(DieCoroutine);
        }
        StartCoroutine(Die(4f));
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
        _crouchInput.performed -= Crouch;
    }
}
