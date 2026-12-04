using System;
using RTS.Events;
using RTS.Units;
using UnityEngine;

public class MeleeCombat : MonoBehaviour
{
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0.01f)] private float attackRange = 1.5f;
    [SerializeField, Min(0.01f)] private float attackRate = 1;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private Unit unit;

    private float nextAttackTime;

    // C# event: notifies other systems about an attack without coupling combat to its listeners.
    public event Action OnAttack;
    
    void Update()
    {
        if (!unit.Health.IsAlive || unit.Movement.HasMoveOrder)
            return;

        if (Time.time < nextAttackTime)
            return;
        
        CombatTarget? target = FindClosestTarget();

        if (!target.HasValue)
            return;

        string attackerName = unit.name;
        string targetName = target.Value.Name;
        
        FaceTarget(target.Value.Transform);
        int damage = target.Value.Damageable.TakeDamage(attackDamage);
        nextAttackTime = Time.time + 1f / attackRate;

        if (damage > 0)
        {
            bool isFatal = !target.Value.Damageable.IsAlive;
            CombatEvents.RaiseDamageDealt(new CombatEventData(attackerName, targetName, damage, isFatal));
        }
        
        OnAttack?.Invoke();
    }

    private CombatTarget? FindClosestTarget()
    {
        float minDistance = float.MaxValue;
        CombatTarget? closestTarget = null;
        
        Collider[] colliders = Physics.OverlapSphere(unit.transform.position, attackRange, targetLayers);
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
