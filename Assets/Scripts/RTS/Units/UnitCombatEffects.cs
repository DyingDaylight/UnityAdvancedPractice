using System;
using UnityEngine;
using UnityEngine.Events;

public class UnitCombatEffects : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private MeleeCombat meleeCombat;
    [SerializeField] private UnitLifecycle lifecycle;
    
    
    // UnityEvent: allows designers to configure attack effects in the Inspector.
    [SerializeField] private UnityEvent<float> onAttackEffects = new UnityEvent<float>();

    // UnityEvent: allows designers to configure hit effects in the Inspector.
    [SerializeField] private UnityEvent onHitEffects = new UnityEvent();

    // UnityEvent: allows designers to configure death effects in the Inspector.
    [SerializeField] private UnityEvent onDeathEffects = new UnityEvent();

    [SerializeField] private UnityEvent onDespawnEffects = new();
    
    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
        health.OnDied += HandleDeath;
        meleeCombat.OnAttack += HandleAttack;
        lifecycle.OnDespawn += HandleDespawn;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
        health.OnDied -= HandleDeath;
        meleeCombat.OnAttack -= HandleAttack;
        lifecycle.OnDespawn -= HandleDespawn;
    }

    private void HandleDamage(int damage)
    {
        if (meleeCombat.IsWindingUp)
            return;
        
        onHitEffects.Invoke();
    }

    private void HandleAttack(float attackRate)
    {
        onAttackEffects.Invoke(attackRate);
    }

    private void HandleDeath()
    {
        onDeathEffects.Invoke();
    }
    
    private void HandleDespawn()
    {
        onDespawnEffects.Invoke();
    }
}
