using System;
using UnityEngine;
using UnityEngine.Events;

public class Crate : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private UnityEvent OnHit;
    
    private void OnEnable()
    {
        health.OnDied += HandleBreak;
        health.OnDamaged += HandleDamage;
    }

    private void OnDisable()
    {
        health.OnDied -= HandleBreak;
        health.OnDamaged -= HandleDamage;
    }

    private void HandleBreak()
    {
        gameObject.SetActive(false);
    }

    private void HandleDamage(int damage)
    {
        OnHit.Invoke();
    }
}
