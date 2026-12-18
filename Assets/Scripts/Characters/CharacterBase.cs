using UnityEngine;
using UnityEngine.Splines;

/// <summary>
/// Base class for all moving characters, with animation and physics logic
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public abstract class CharacterBase : MonoBehaviour
{
    protected static readonly float EPSILON = 0.001f;
    private static readonly int GROUND_MAX_TIME = 30;

    [Header("Movement")]
    [SerializeField] protected float lookXSpeed = 2f;
    [SerializeField] protected float lookYSpeed = 2f;
    [SerializeField] protected float maxSpeed = 5f;
    [SerializeField] protected float moveForce = 20f;
    [SerializeField] protected float jumpForce = 7f;
    [SerializeField] protected float pushForce = 5f;
    [SerializeField] protected GameObject _prefabBlood;
    [SerializeField] protected LayerMask _trainPlatformLayer;

    protected Rigidbody body;
    protected CharacterAnimation characterAnimation;
    protected Vector2 _move;
    protected Vector2 _look;
    protected Vector3 _localVelocity;
    protected Vector2 _animMove;

    protected bool _fell = false;
    protected TrainController _fellFromTrain;

    protected int _groundTime = 0;

    public bool IsCrouching { get; protected set; }

    public TrainController CurrentTrain { get; protected set; }

    public bool IsAttached => CurrentTrain != null;
    public bool IsJumping { get; protected set; }
    public bool IsPushing { get; set; }

    protected virtual void Awake()
    {
        body = GetComponent<Rigidbody>();
        characterAnimation = GetComponent<CharacterAnimation>();
    }
    protected virtual void Start()
    {
        _look.x = transform.eulerAngles.y / lookXSpeed;
    }

    protected virtual void Update()
    {
        Vector3 moveDirection = Mathf.Abs(_move.y) > EPSILON ? new(0, 0, _move.y) : new(_move.x, 0, 0);
        if (moveDirection.magnitude > EPSILON)
        {
            body.AddRelativeForce(body.mass * moveForce * 50 * Time.deltaTime * moveDirection);
        }

        Vector3 horizontalVelocity = new(body.linearVelocity.x, 0, body.linearVelocity.z);

        float maxDesiredSpeed = Mathf.Clamp01(moveDirection.magnitude) * maxSpeed;

        if (moveDirection.magnitude > EPSILON && horizontalVelocity.magnitude > maxDesiredSpeed)
        {
            horizontalVelocity = horizontalVelocity.normalized * maxDesiredSpeed;
            body.linearVelocity = new(horizontalVelocity.x, body.linearVelocity.y, horizontalVelocity.z);
        }

        // Send data to animator
        _localVelocity = transform.InverseTransformDirection(horizontalVelocity);
        characterAnimation.SetMovement(_localVelocity, maxSpeed);

        transform.rotation = Quaternion.Euler(0f, _look.x * lookXSpeed, 0f);
        Camera camera = GetComponentInChildren<Camera>();
        if (!IsCrouching && camera != null) camera.transform.parent.localRotation = Quaternion.Euler(Mathf.Clamp(_look.y * lookYSpeed, -80f, 80f), 0f, 0f);
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, 1.1f, _trainPlatformLayer))
        {
            IsJumping = false;
            if (_groundTime < GROUND_MAX_TIME && Mathf.Abs(body.linearVelocity.y) < EPSILON)
            {
                _groundTime++;
            }
        } else
        {
            IsJumping = true;
            _groundTime = 0;
        }
    }

    private bool IsGrounded()
    {
        return _groundTime >= GROUND_MAX_TIME;
    }

    public void TryJump()
    {
        if (IsGrounded())
        {
            _groundTime = 0;
            Jump();
        }
    }

    public void Jump()
    {
        if (!IsAttached)
            return;

        IsJumping = true;

        if (!IsCrouching)
        {
            characterAnimation.Play("jump", 0.05f);
        }

        body.AddForce(body.mass * jumpForce * transform.up, ForceMode.Impulse);
    }

    public void Push(CharacterBase other)
    {
        if (!IsAttached)
            return;

        if (!IsPushing)
        {
            IsPushing = true;
            if (!IsCrouching)
            {
                characterAnimation.Play("push", 0.05f);
            }
        }

        Vector3 pushDir = other.transform.position - this.transform.position;
        pushDir.y = 0;
        pushDir.Normalize();
        other.TakeKnockback(pushDir, Vector3.Dot(this.transform.forward, pushDir) * body.mass * pushForce);
    }

    public virtual void AttachToTrain(TrainController train)
    {
        CurrentTrain = train;
    }

    public virtual void DetachFromTrain()
    {
        CurrentTrain = null;
    }

    public void TakeKnockback(Vector3 direction, float force)
    {
        body.AddForce(direction.normalized * force, ForceMode.Impulse);
    }

    protected virtual void HandleTerrainCollision()
    {
        GetComponent<AudioSource>().Play();
    }

    protected virtual void HandleBridgeCollision(Collider collider, BridgeObstacle obstacle)
    {
        GetComponent<AudioSource>().Play();
    }

    /// <summary>
    /// Handles the collistion with the side of a train (character landed on top of a train)
    /// </summary>
    /// <param name="contact"></param>
    protected void HandleRoofCollision(TrainController train)
    {
        AttachToTrain(train);
    }

    /// <summary>
    /// Handles the collistion with the side of a train (character fell)
    /// </summary>
    /// <param name="contact"></param>
    protected virtual void HandleSideCollision(ContactPoint contact)
    {
        this.TakeKnockback(contact.impulse, 200);
        //body.constraints = RigidbodyConstraints.None; // Creates too much spin even when limiting it
    }
    public virtual void UpdateTrainPosition()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!this._fell)
        {
            if (collision.collider.TryGetComponent<TerrainCollider>(out _))
            {
                DetachFromTrain();
                HandleTerrainCollision();
            }
        }
        else return;

        if (collision.collider.TryGetComponent(out CharacterBase other))
        {
            Push(other);
        } else if (collision.collider.TryGetComponent(out TrainController train))
        {
            ContactPoint contact = collision.GetContact(0);

            // Check whether we hit the side or the roof
            float upwardDot = Vector3.Dot(contact.normal, train.transform.up);

            if (upwardDot < TrainController.UpwardCollisionThreshold)
            {
                this._fellFromTrain = train;
                HandleSideCollision(contact);
            }
            else
            {
                HandleRoofCollision(train);
            }
        }       
    }

    private void OnCollisionStay(Collision collision)
    {
        if (this._fell)
        {
            if (collision.collider.TryGetComponent<TerrainCollider>(out _))
            {
                DetachFromTrain();
                GameObject d = Instantiate(_prefabBlood, transform.position + 0.1f * Vector3.up, Quaternion.Euler(90, 0, 0));
                Destroy(d, 5f);
                body.maxAngularVelocity = 0.1f;
                if (body.linearVelocity.magnitude > 0.1)
                {
                    body.AddRelativeForce(-body.linearVelocity * 0.1f);
                }
            }
            return;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BridgeObstacle obstacle))
        {
            DetachFromTrain();
            HandleBridgeCollision(other, obstacle);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        this._groundTime = 0;
    }

    private void OnTriggerStay(Collider other)
    {
        this._groundTime++;
    }
}