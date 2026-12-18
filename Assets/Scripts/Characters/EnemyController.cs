using UnityEngine;

/// <summary>
/// Enemy character specialized logic and overrides, based on character code
/// </summary>
public class EnemyController : CharacterBase
{
    public static float STOPPING_DISTANCE = 0.1f;
    public CharacterBase Target { get; set; }

    /// <summary>
    /// Fake a movement and look input based on its target
    /// </summary>
    public void CalcMovementInput()
    {
        if (Target == null) return;
        Vector3 posDiff = Target.transform.position - transform.position;

        // Ignore height difference
        posDiff.y = 0f;

        _move = posDiff.magnitude > STOPPING_DISTANCE && !_fell
            ? new Vector2(0, 0.5f)
            : IsJumping
                ? new Vector2(0, 1)
                : Vector2.zero;

        float angle = Vector3.SignedAngle(Vector3.forward, posDiff.normalized, Vector3.up);

        if (!IsJumping)
        {
            _look = new Vector2(angle / lookXSpeed, 0f);
        }
    }

    /// <summary>
    /// Logic to jump from one train to another
    /// </summary>
    /// <param name="targetTrain"></param>
    public void JumpToTrain(TrainController targetTrain)
    {

        if (CurrentTrain == null) return;

        _move = new Vector2(0, 1);

        Vector3 direction =
            targetTrain.transform.position - CurrentTrain.transform.position;

        direction.y = 0f;
        direction.Normalize();

        // Snap to the nearest perpendicular direction.
        Vector3 right = CurrentTrain.transform.right;

        Vector3 jumpDirection =
            Vector3.Dot(direction, right) >= 0f ? right : -right;

        float angle = Vector3.SignedAngle(
            Vector3.forward,
            jumpDirection,
            Vector3.up
        );

        _look = new Vector2(angle / lookXSpeed, 0f);

        Jump();

        body.AddForce(100f * body.mass * jumpDirection, ForceMode.Impulse);
    }

    public override void AttachToTrain(TrainController train)
    {
        base.AttachToTrain(train);
        transform.SetParent(train.transform, true);
    }

    public override void DetachFromTrain()
    {
        transform.SetParent(null, true);
        base.DetachFromTrain();
    }

    /// <summary>
    /// Override of the terrain collision
    /// </summary>
    protected override void HandleTerrainCollision()
    {
        base.HandleTerrainCollision();
        GameObject d = Instantiate(_prefabBlood, transform.position, Quaternion.identity);
        d.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        Destroy(d, 5f);
        // Add a force to keep train speed inertia even when removing parenting of objects
        TrainController train = _fellFromTrain == null ? GameManager.Instance.Trains[0] : _fellFromTrain;
        TakeKnockback(-train.transform.forward, 8000);
        this._fell = true;
        body.constraints = RigidbodyConstraints.None;
        GameManager.Instance.RemoveEnemy(this);
        Destroy(this.gameObject, 1f);
    }

    /// <summary>
    /// Override of the bridge collision
    /// </summary>
    protected override void HandleBridgeCollision(Collider collider, BridgeObstacle obstacle)
    {
        base.HandleBridgeCollision(collider, obstacle);
        Vector3 hitPos = collider.ClosestPointOnBounds(transform.position) + new Vector3(0, 3, 0);
        GameObject d = Instantiate(_prefabBlood, hitPos, Quaternion.identity);
        Destroy(d, 3f);
        body.constraints = RigidbodyConstraints.None;
        this._fell = true;
        GameManager.Instance.RemoveEnemy(this);
        Destroy(this.gameObject, 2f);
    }

    protected override void Update()
    {
        if (_fell || IsJumping) return;

        base.Update();
    }
}