using System;
using UnityEngine;

[Serializable]
public class ProjectileAttack : Attack
{
    public float Speed;
    public GameObject ProjectilePrefab;

    public override void DoAttack(Vector2 attackerPosition, Vector2 aimDirection, Vector2 facingDirection)
    {
        // TODO
        GameObject.Instantiate(ProjectilePrefab);
    }
}
