using UnityEngine;

public class Spreader : Damageable
{
    [SerializeField]
    private Vector2 _attackIntervalRange = new Vector2(10, 20);
    [SerializeField]
    private RadialAttack _dirtyAreasAttack;

    private float _timeRemaining;

    private void Start()
    {
        _timeRemaining = Random.Range(_attackIntervalRange.x, _attackIntervalRange.y);
    }

    private void FixedUpdate()
    {
        if (_timeRemaining <= 0)
        {
            // direction only matters if we decide to add an offset
            _dirtyAreasAttack.DoAttack(transform.position, Vector2.up, Vector2.up);

            _timeRemaining = Random.Range(_attackIntervalRange.x, _attackIntervalRange.y);
        }
        else
        {
            _timeRemaining -= Time.deltaTime;
        }
    }

    public override void Die()
    {
        base.Die();

        // TODO: death animation, etc

        Destroy(gameObject);
    }
}
