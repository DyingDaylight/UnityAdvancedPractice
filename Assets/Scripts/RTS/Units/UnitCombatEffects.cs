using System;
using UnityEngine;
using UnityEngine.Events;

public class UnitCombatEffects : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private MeleeCombat meleeCombat;

    // UnityEvent: allows designers to configure attack effects in the Inspector.
    [SerializeField] private UnityEvent onAttackEffects = new UnityEvent();

    // UnityEvent: allows designers to configure hit effects in the Inspector.
    [SerializeField] private UnityEvent onHitEffects = new UnityEvent();

    // UnityEvent: allows designers to configure death effects in the Inspector.
    [SerializeField] private UnityEvent onDeathEffects = new UnityEvent();

    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
        health.OnDied += HandleDeath;
        meleeCombat.OnAttack += HandleAttack;
    }

    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
        health.OnDied -= HandleDeath;
        meleeCombat.OnAttack -= HandleAttack;
    }

    private void HandleDamage(int damage)
    {
        onHitEffects.Invoke();
    }

    private void HandleAttack()
    {
        onAttackEffects.Invoke();
    }

    private void HandleDeath()
    {
        onDeathEffects.Invoke();
    }
}
