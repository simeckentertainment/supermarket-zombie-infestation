using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [SerializeField]
    protected Animator Animator;

    private float _xScale;

    private bool _running;
    public bool Running
    {
        get
        {
            return _running;
        }
        set
        {
            _running = value;
            Animator.SetBool("Running", _running);
        }
    }

    private void Start()
    {
        _xScale = Mathf.Abs(transform.localScale.x);
    }

    public CharacterDirection Direction { get; private set; }

    public void SetDirection(float xDirection)
    {
        if (xDirection > 0)
        {
            SetDirection(CharacterDirection.Right);
        }
        else if (xDirection < 0)
        {
            SetDirection(CharacterDirection.Left);
        }

        // do not change direction if xDirection is zero
    }

    public void SetDirection(CharacterDirection direction)
    {
        Direction = direction;

        if (direction == CharacterDirection.Left)
        {
            transform.localScale = new Vector3(-_xScale, transform.localScale.y, transform.localScale.z);
        }
        else if (direction == CharacterDirection.Right)
        {
            transform.localScale = new Vector3(_xScale, transform.localScale.y, transform.localScale.z);
        }
    }

    public void SetBool(string name, bool value)
    {
        Animator.SetBool(name, value);
    }
}
