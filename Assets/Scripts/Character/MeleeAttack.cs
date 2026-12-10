using System;
using UnityEngine;

[Serializable]
public class MeleeAttack : Attack
{
    public Vector2 Hitbox;

    [SerializeField]
    private GameObject _cleanAreaMaskPrefab;

    public float Range => OffsetDistance + (Hitbox.y / 2);

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection, Vector2 facingDirection)
    {
        var originPosition = GetAttackOrigin(attackerPosition, facingDirection);
        var origin = originPosition + (aimDirection * OffsetDistance);
        var angle = Vector2.SignedAngle(Vector2.up, aimDirection);

        var hitResults = Physics2D.OverlapBoxAll(origin, Hitbox, angle, DamageLayers);

        DebugUtility.DrawBoxCast(origin, Hitbox, angle, aimDirection, 0);

        foreach (var hit in hitResults)
        {
            if (hit.TryGetComponent<Damageable>(out var damageable) &&
                PhysicsUtility.HasLineOfSight(originPosition, hit.transform.position, BlockingLayers))
            {
                DealDamage(damageable, origin);
            }
        }
    }
}
