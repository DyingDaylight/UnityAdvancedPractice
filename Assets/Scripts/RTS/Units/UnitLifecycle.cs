using RTS.Events;
using RTS.Units;
using UnityEngine;
using UnityEngine.Events;

public class UnitLifecycle : MonoBehaviour
{
    [SerializeField] private Unit unit;
    [SerializeField, Min(0f)] private float destroyDelay = 2f;
    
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
        
        Destroy(gameObject, destroyDelay);
    }
}
