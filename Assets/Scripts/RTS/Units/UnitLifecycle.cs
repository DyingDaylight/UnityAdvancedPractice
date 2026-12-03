using RTS.Events;
using RTS.Units;
using UnityEngine;
using UnityEngine.Events;

public class UnitLifecycle : MonoBehaviour
{
    [SerializeField] private Unit unit;
    [SerializeField, Min(0f)] private float destroyDelay = 2f;

    // UnityEvent: allows designers to configure death effects in the Inspector.
    [SerializeField] private UnityEvent onDeathEffects = new UnityEvent();
    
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
        onDeathEffects.Invoke();
        
        Destroy(gameObject, destroyDelay);
    }
}
