using System;
using RTS.Events;
using RTS.Units;
using UnityEngine;

public class MeleeCombat : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private Unit unit;

    [Header("Chase")]
    [SerializeField, Min(0.01f)] private float approachDistance = 1f;
    [SerializeField, Min(0.01f)] private float repathInterval = 0.25f;
    
    private CombatTarget? orderedTarget;
    private CombatTarget? attackTarget;
    
    private float nextAttackTime;
    private float nextRepathTime;
    
    private int AttackDamage => unit.Config.AttackDamage;
    private float AttackRange => unit.Config.AttackRange;
    
    public bool HasAttackOrder => orderedTarget.HasValue;
    public bool IsAttacking { get; private set; }
    public bool IsWindingUp => IsAttacking && attackTarget.HasValue;

    // C# event: notifies other systems about an attack without coupling combat to its listeners.
    public event Action<float> OnAttack;

    private void OnEnable()
    {
        unit.Health.OnDied += ClearAttackTarget;
    }

    private void OnDisable()
    {
        unit.Health.OnDied -= ClearAttackTarget;
        ClearAttackTarget();
    }

    void Update()
    {
        if (!unit.Health.IsAlive || unit.Movement.IsJumping || IsAttacking)
            return;
        
        if (orderedTarget.HasValue)
        {
           HandleAttackOrder();
           return;
        }

        if (unit.Movement.HasMoveOrder)
            return;

        if (Time.time < nextAttackTime)
            return;
        
        CombatTarget? target = FindClosestTarget(AttackRange);

        if (target.HasValue)
            StartAttack(target.Value);
    }
    
    public void SetAttackTarget(CombatTarget target)
    {
        if (target.Transform == null || !target.Damageable.IsAlive)
            return;
        
        ClearAttackTarget();
        
        orderedTarget = target;
        target.Damageable.OnDied += ClearAttackTarget;
        
        nextRepathTime = 0f;
        unit.Movement.CancelMoveOrder();
    }

    public void ClearAttackTarget()
    {
        if (!orderedTarget.HasValue)
            return;
        
        orderedTarget.Value.Damageable.OnDied -= ClearAttackTarget;
        orderedTarget = null;
        
        if (unit.Health.IsAlive)
            unit.Movement.CancelMoveOrder();
    }

    public void EndAttack()
    {
        attackTarget = null;
        IsAttacking = false;
    }
    
    private void HandleAttackOrder()
    {
        CombatTarget target = orderedTarget.Value;

        if (target.Transform == null || !target.Damageable.IsAlive)
        {
            ClearAttackTarget();
            return;
        }
        
        Vector3 targetPosition = target.Transform.position;
        
        if (Vector3.Distance(transform.position, targetPosition) <= AttackRange)
        {
            if (unit.Movement.HasMoveOrder)
                unit.Movement.CancelMoveOrder();
            
            StartAttack(target);
            return;
        }

        ChaseTarget(target.Transform.position);
    }

    private void StartAttack(CombatTarget target)
    {
        if (IsAttacking || Time.time < nextAttackTime)
            return;
        
        IsAttacking = true;
        attackTarget = target;
        
        FaceTarget(target.Transform);
        
        float attackRate = unit.Config.GetRandomAttackRate();
        nextAttackTime = Time.time + 1f / attackRate;
        
        OnAttack?.Invoke(attackRate);
    }

    public void ApplyAttackDamage()
    {
        if (!attackTarget.HasValue)
            return;
        
        CombatTarget target = attackTarget.Value;
        attackTarget = null;
        
        if (!unit.Health.IsAlive || unit.Movement.HasMoveOrder)
            return;
        
        if (target.Transform == null || !target.Damageable.IsAlive)
            return;
        
        if (Vector3.Distance(transform.position, target.Transform.position) > AttackRange)
            return;
        
        string attackerName = unit.name;
        string targetName = target.Name;
        
        int damage = target.Damageable.TakeDamage(AttackDamage);
        
        if (damage > 0)
        {
            bool isFatal = !target.Damageable.IsAlive;
            CombatEvents.RaiseDamageDealt(new CombatEventData(attackerName, targetName, damage, isFatal));
        }    
    }

    private void ChaseTarget(Vector3 targetPosition)
    {
        if (unit.Movement.TryGetActiveDestination(out Vector3 destination) &&
            Vector3.Distance(destination, targetPosition) <= AttackRange)
            return;
        
        if (Time.time < nextRepathTime)
            return;
        
        Vector3 direction = transform.position - targetPosition;
        direction.y = 0f;
        direction.Normalize();
        
        Vector3 newDestination = targetPosition + direction * approachDistance;
        
        unit.Movement.SendTo(newDestination);
        
        nextRepathTime = Time.time + repathInterval;
    }
    
    public CombatTarget? FindClosestTarget(float range)
    {
        float minDistance = float.MaxValue;
        CombatTarget? closestTarget = null;
        
        Collider[] colliders = Physics.OverlapSphere(unit.transform.position, range, targetLayers);
        foreach (Collider collider in colliders) 
        {
            if (!collider.TryGetComponent<IDamageable>(out IDamageable damageable))
                continue;
            
            if (collider.TryGetComponent<ITeamMember>(out var teamMember) && teamMember.Team == unit.Team)
                continue;

            if (!damageable.IsAlive)
                continue;
            
            float distance = Vector3.Distance(unit.transform.position, collider.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTarget = new CombatTarget(collider.gameObject.name, damageable, collider.transform);
            }
        }

        return closestTarget;
    }
    
    private void FaceTarget(Transform targetTransform)
    {
        Vector3 direction = targetTransform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
