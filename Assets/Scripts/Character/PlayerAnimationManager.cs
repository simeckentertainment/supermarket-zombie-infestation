using UnityEngine;

public class PlayerAnimationManager : AnimationManager
{
    [SerializeField]
    private Player _player;

    [SerializeField]
    private PlayerTorsoController _torsoController;
    [SerializeField]
    private PlayerArmController _leftArmController;
    [SerializeField]
    private PlayerArmController _rightArmController;

    protected override void LateUpdate()
    {
        base.LateUpdate();

        _torsoController.Running = _baseController.Running;
        _torsoController.SetDirection(_character.FacingDirection.x);

        var invertedAim = _torsoController.Direction == CharacterDirection.Left;
        if (_player.AimingArm == CharacterDirection.Left)
        {
            _rightArmController.Aiming = false;
            _leftArmController.Aiming = true;
            _leftArmController.SetAimDirection(_character.AimDirection, invertedAim);
        }
        else if (_player.AimingArm == CharacterDirection.Right)
        {
            _leftArmController.Aiming = false;
            _rightArmController.Aiming = true;
            _rightArmController.SetAimDirection(_character.AimDirection, invertedAim);
        }
        else
        {
            _leftArmController.Aiming = false;
            _rightArmController.Aiming = false;
        }
    }
}
