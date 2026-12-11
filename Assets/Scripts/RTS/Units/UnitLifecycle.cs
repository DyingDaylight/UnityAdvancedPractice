using System;
using System.Collections;
using RTS.Events;
using RTS.Units;
using UnityEngine;

public class UnitLifecycle : MonoBehaviour
{
    [SerializeField] private Unit unit;
    [SerializeField, Min(0f)] private float destroyDelay = 2f;
    
    public event Action OnDespawn;
    
    private void OnEnable()
    {
        unit.Health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        unit.Health.OnDied -= HandleDeath;
    }

    private void HandleDeath()
    {
        unit.Movement.Stop();
        
        UnitEvents.RaiseUnitDied(unit);
        
        StartCoroutine(DespawnRoutine());
    }
    
    private IEnumerator DespawnRoutine()
    {
        yield return new WaitForSeconds(destroyDelay);

        OnDespawn?.Invoke();

        Destroy(gameObject);
    }
}
