using System;
using UnityEngine;

[Serializable]
public class RadialAttack : Attack
{
    public float AttackRadius;

    public float Range => OffsetDistance + AttackRadius;

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection)
    {
        var originPosition = GetAttackOrigin(attackerPosition, aimDirection);
        var origin = originPosition + (aimDirection * OffsetDistance);
        var hitResults = Physics2D.OverlapCircleAll(origin, AttackRadius, DamageLayers);

        foreach (var hit in hitResults)
        {
            if (hit.TryGetComponent<Damageable>(out var damageable) &&
                PhysicsUtility.HasLineOfSight(originPosition, hit.transform.position, BlockingLayers))
            {
                DealDamage(damageable, originPosition);
            }
        }
    }
}
