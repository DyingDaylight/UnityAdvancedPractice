using System;
using RTS.Units;
using UnityEngine;

public class MeleeCombat : MonoBehaviour
{
    [SerializeField, Min(1)] private int attackDamage = 10;
    [SerializeField, Min(0.01f)] private float attackRange = 1.5f;
    [SerializeField, Min(0.01f)] private int attackRate = 1;
    [SerializeField] private LayerMask unitLayer;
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
        
        Unit target = FindClosestEnemy();

        if (target == null)
            return;
        
        FaceTarget(target);
        target.Health.TakeDamage(attackDamage);
        nextAttackTime = Time.time + 1f / attackRate;
        
        OnAttack?.Invoke();
    }

    private Unit FindClosestEnemy()
    {
        float minDistance = float.MaxValue;
        Unit closest = null;
        
        Collider[] colliders = Physics.OverlapSphere(unit.transform.position, attackRange, unitLayer);
        foreach (Collider collider in colliders) 
        {
            if (!collider.TryGetComponent<Unit>(out Unit candidate))
                continue;

            if (candidate == unit)
                continue;

            if (candidate.Team == unit.Team)
                continue;

            if (!candidate.Health.IsAlive)
                continue;

            float distance = Vector3.Distance(unit.transform.position, candidate.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = candidate;
            }
        }
        
        return closest;
    }
    
    private void FaceTarget(Unit target)
    {
        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
