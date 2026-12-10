using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private Character _character;
    [SerializeField]
    private MeleeAttack _meleeAttack;
    [SerializeField]
    private float _idleSpeedMultiplier = 0.5f;
    [SerializeField]
    private Vector2 _idleMoveIntervalRange = new Vector2(2, 4);
    [SerializeField]
    private Vector2 _idleMoveDelayIntervalRange = new Vector2(1, 2);

    public Collider2D Target { get; set; }

    private Vector2 _idleTargetDirection;
    private float _idleMoveCountdown;
    private float _idleMoveDelayCountdown;

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }
    }

    private void Update()
    {
        if (Target != null)
        {
            ChaseTarget();
        }
        else
        {
            Idle();
        }
    }

    private void ChaseTarget()
    {
        _character.MoveSpeedMultiplier = 1;

        var closestTargetPoint = Physics2D.Distance(Target, _character.Collider).pointA;
        var distance = closestTargetPoint - (Vector2)transform.position;
        var aimDirection = distance.normalized;

        if (aimDirection != Vector2.zero)
        {
            _character.QueueAim(aimDirection);
        }

        if (distance.magnitude < _meleeAttack.Range)
        {
            _character.QueueMove(Vector2.zero);
            _character.QueueAttack(_meleeAttack);
        }
        else
        {
            _character.QueueMove(aimDirection);
        }
    }

    private void Idle()
    {
        _idleMoveCountdown -= Time.deltaTime;
        if (_idleMoveCountdown <= 0)
        {
            _character.QueueMove(Vector2.zero);
            _idleMoveDelayCountdown -= Time.deltaTime;
            if (_idleMoveCountdown < -_idleMoveDelayCountdown)
            {
                var randomX = Random.Range(-1f, 1f);
                var randomY = Random.Range(-1f, 1f);
                _idleTargetDirection = new Vector2(randomX, randomY).normalized;
                _idleMoveCountdown = Random.Range(_idleMoveIntervalRange.x, _idleMoveIntervalRange.y);
                _idleMoveDelayCountdown = Random.Range(_idleMoveDelayIntervalRange.x, _idleMoveDelayIntervalRange.y);
            }
        }
        else
        {
            _character.MoveSpeedMultiplier = _idleSpeedMultiplier;
            _character.QueueMove(_idleTargetDirection);
            _character.QueueAim(_idleTargetDirection);
            _character.QueueFacing(_idleTargetDirection);
        }
    }
}
