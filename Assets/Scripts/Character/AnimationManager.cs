using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField]
    protected Character _character;

    [SerializeField]
    protected AnimationController _baseController;

    // handle animations on LateUpdate so we can be sure all player/character updates have run first
    protected virtual void LateUpdate()
    {
        _baseController.SetDirection(_character.MoveDirection.x);
        _baseController.Running = _character.MoveDirection.magnitude > 0;
    }
}
