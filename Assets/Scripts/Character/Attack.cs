using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class Attack
{
    public LayerMask DamageLayers;
    public LayerMask BlockingLayers = PhysicsUtility.DefaultLayerMask;
    public float Damage;
    public float AmmoPerShot;
    // Attacks define timing, but do not DO timing. Characters handle attack timing in FixedUpdate
    public float Delay;
    public float OffsetDistance;
    public float OriginOffsetX;
    public float OriginOffsetY;
    public float Cooldown;
    public List<DamageFalloffRange> DamageFalloffRanges;

    public Vector2 OriginOffset => new Vector2(OriginOffsetX, OriginOffsetY);
    public Vector2 NegativeOriginOffset => new Vector2(-OriginOffsetX, OriginOffsetY);

    public abstract void DoAttack(Vector2 attackerPosition, Vector2 aimDirection, Vector2 facingDirection);

    public Vector2 GetAttackOrigin(Vector2 attackerPosition, Vector2 facingDirection)
    {
        var xOffset = facingDirection.x >= 0 ? OriginOffsetX : -OriginOffsetX;
        return attackerPosition + new Vector2(xOffset, OriginOffsetY);
    }

    protected virtual void DealDamage(Damageable damageable, Vector2 originPosition)
    {
        var damage = Damage;
        if (DamageFalloffRanges.Count > 0)
        {
            // Check the distance from the attacker to the target.
            // Find the maximum DamageFalloffRange where the distance is greater than that range.
            // Then use the multiplier associated with that DamageFalloffRange to change the damage.
            var closestTargetPoint = damageable.Collider.bounds.ClosestPoint(originPosition);
            var distance = Vector2.Distance(closestTargetPoint, originPosition);

            var maxRange = DamageFalloffRange.Default;
            foreach (var falloffRange in DamageFalloffRanges)
            {
                if (distance > falloffRange.Range  && maxRange.Range < falloffRange.Range)
                {
                    maxRange = falloffRange;
                }
            }

            damage *= maxRange.DamageMultiplier;
        }

        damageable.TakeDamage(damage);
    }
}
