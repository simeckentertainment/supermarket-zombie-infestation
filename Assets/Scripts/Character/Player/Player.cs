using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Character _character;

    [SerializeField]
    private PlayerInput _playerInput;

    [SerializeField]
    private HitscanAttack _gunAttack;

    [SerializeField]
    private MeleeAttack _cleanAttack;

    [SerializeField]
    private float _aimWeaponTime = 3;

    private InputAction _aimAction;
    private InputAction _moveAction;
    private InputAction _shootAction;
    private InputAction _cleanAction;
    private InputAction _interactAction;

    private float _timeSinceLastAttack = 0;

    public CharacterDirection AimingArm { get; private set; }

    private static Player _instance;
    public static Player Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindAnyObjectByType<Player>();
            }

            return _instance;
        }
    }

    public Character Character => _character;

    private void Awake()
    {
        if (_character == null)
        {
            _character = GetComponent<Character>();
        }

        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }

        _aimAction = _playerInput.actions["Aim"];
        _moveAction = _playerInput.actions["Move"];
        _shootAction = _playerInput.actions["Shoot"];
        _cleanAction = _playerInput.actions["Clean"];
        _interactAction = _playerInput.actions["Interact"];
    }

    private void Update()
    {
        Move(_moveAction.ReadValue<Vector2>());
        Aim(_aimAction.ReadValue<Vector2>());
        Attack();
        Interact();
    }

    private void FixedUpdate()
    {
        if (_timeSinceLastAttack <= 0)
        {
            AimingArm = CharacterDirection.None;
        }
        else
        {
            _timeSinceLastAttack -= Time.deltaTime;
        }
    }

    private void OnDestroy()
    {
        _instance = null;
    }

    private void Aim(Vector2 aimVector)
    {
        Vector2 nextAimDirection;

        if (_playerInput.currentControlScheme == "Keyboard")
        {
            var screenPosition = aimVector;
            var worldPosition = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, -Camera.main.transform.position.z));

            nextAimDirection = worldPosition - transform.position;
            _character.QueueFacing(nextAimDirection);

            if (AimingArm == CharacterDirection.Left)
            {
                nextAimDirection -= nextAimDirection.x >= 0 ? _gunAttack.OriginOffset : _gunAttack.NegativeOriginOffset; /*_gunAttack.GetAttackOrigin(transform.position, aimVector);*/
            }
            else if (AimingArm == CharacterDirection.Right)
            {
                nextAimDirection -= nextAimDirection.x >= 0 ? _cleanAttack.OriginOffset : _cleanAttack.NegativeOriginOffset;/*_cleanAttack.GetAttackOrigin(transform.position, aimVector);*/
            }
        }
        else
        {
            nextAimDirection = aimVector;
            _character.QueueFacing(nextAimDirection);
        }

        if (nextAimDirection != Vector2.zero)
        {
            _character.QueueAim(nextAimDirection.normalized);
        }
    }

    private void Move(Vector2 moveVector)
    {
        _character.QueueMove(moveVector);
    }

    private void Attack()
    {
        if (_shootAction.IsPressed()) // TODO: or WasPressedThisFrame for semi auto fire
        {
            _character.QueueAttack(_gunAttack);

            _timeSinceLastAttack = _aimWeaponTime;

            AimingArm = CharacterDirection.Left;
        }
        else if (_cleanAction.IsPressed())
        {
            _character.QueueAttack(_cleanAttack);

            _timeSinceLastAttack = _aimWeaponTime;

            AimingArm = CharacterDirection.Right;
        }
    }

    private void Interact()
    {
        if (_interactAction.WasPressedThisFrame())
        {
            _character.StartInteract();
        }

        _character.SetInteract(_interactAction.IsPressed());
    }
}
