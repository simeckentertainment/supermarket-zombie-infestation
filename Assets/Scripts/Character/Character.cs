using System;
using System.Collections.Generic;
using UnityEngine;

public class Character : Damageable
{
    [SerializeField]
    private Rigidbody2D _rigidbody;
    [SerializeField]
    private float _speed = 2;
    [SerializeField]
    private float _ammoReserve = 100;
    [SerializeField]
    private float _ammoReserveMax = 100;

    private Vector2 _inputMoveDirection = Vector2.zero;
    private Vector2 _inputAimDirection = Vector2.zero;
    private Vector2 _inputFacingDirection = Vector2.zero;
    private Attack _inputAttack;

    private float _attackDelayTime;
    private float _attackCooldownTime;
    private bool _attackPerformed;
    private bool _interactHeld;

    public Action OnAmmoChanged;

    public float MaxAmmo => _ammoReserveMax;
    public float CurrentAmmo => _ammoReserve;
    public Vector2 MoveDirection => _inputMoveDirection;
    public Vector2 FacingDirection => _inputFacingDirection;
    public Vector2 AimDirection => _inputAimDirection;

    public List<Interactable> NearbyInteractables { get; private set; } = new List<Interactable>();

    public float MoveSpeedMultiplier { get; set; } = 1;

    protected override void Awake()
    {
        base.Awake();

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = _inputMoveDirection * _speed * MoveSpeedMultiplier;

        if (_inputAttack != null)
        {
            RunAttack();
        }

        if (_interactHeld)
        {
            var interactable = GetNearestInteractable();
            interactable?.OnInteractionHeld(this);
        }
    }

    public void QueueAim(Vector2 direction)
    {
        _inputAimDirection = direction;
    }

    public void QueueFacing(Vector2 direction)
    {
        _inputFacingDirection = direction;
    }

    public void QueueMove(Vector2 direction)
    {
        _inputMoveDirection = direction;
    }

    public void QueueAttack(Attack attack)
    {
        if (_inputAttack != null)
        {
            // don't queue an attack while one is in progress
            // TODO: consider input buffering here (probably unnecessary)
            return;
        }

        _inputAttack = attack;
        _attackDelayTime = attack.Delay;
        _attackCooldownTime = attack.Cooldown;
    }

    public void SetInteract(bool interacting)
    {
        _interactHeld = interacting;
    }

    public void StartInteract()
    {
        var interactable = GetNearestInteractable();
        if (interactable != null)
        {
            interactable.OnInteractionStarted(this);
        }
    }

    public void AddAmmo(float amount)
    {
        ChangeAmmo(_ammoReserve + amount);
    }

    public void ReduceAmmo(float amount)
    {
        ChangeAmmo(_ammoReserve - amount);
    }

    private void RunAttack()
    {
        if (_attackDelayTime > 0)
        {
            _attackDelayTime -= Time.deltaTime;
        }
        else if (!_attackPerformed)
        {
            if (_ammoReserve >= _inputAttack.AmmoPerShot)
            {
                _inputAttack.DoAttack(transform.position, _inputAimDirection, _inputFacingDirection);
                ReduceAmmo(_inputAttack.AmmoPerShot);
            }
            else
            {
                // TODO: Out of ammo effect
            }
            _attackPerformed = true;
        }
        else if (_attackCooldownTime > 0)
        {
            _attackCooldownTime -= Time.deltaTime;
        }
        else
        {
            _inputAttack = null;
            _attackPerformed = false;
        }
    }

    private Interactable GetNearestInteractable()
    {
        var minDistance = float.MaxValue;
        Interactable minDistanceInteractable = null;

        foreach (var interactable in NearbyInteractables)
        {
            var distance = Vector3.Distance(interactable.transform.position, transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                minDistanceInteractable = interactable;
            }
        }

        return minDistanceInteractable;
    }

    private void ChangeAmmo(float amount)
    {
        if (amount > _ammoReserveMax)
        {
            amount = _ammoReserveMax;
        }
        if (amount < 0)
        {
            amount = 0;
        }

        _ammoReserve = amount;
        // TODO: update ammo display with events
        OnAmmoChanged?.Invoke();
    }

    public override void Die()
    {
        base.Die();

        // TODO: death animation, etc

        Destroy(gameObject);
    }
}
