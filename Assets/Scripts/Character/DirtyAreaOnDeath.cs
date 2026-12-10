using UnityEngine;

public class DirtyAreaOnDeath : OnDeathEffect
{
    [SerializeField]
    private RadialAttack _dirtyAreasAttack;

    protected override void OnDeath()
    {
        _dirtyAreasAttack.DoAttack(_character.transform.position, _character.AimDirection, _character.FacingDirection);
    }
}
