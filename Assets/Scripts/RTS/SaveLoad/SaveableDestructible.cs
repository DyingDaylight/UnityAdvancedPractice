using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PersistentId))]
[RequireComponent(typeof(Health))]
public class SaveableDestructible : MonoBehaviour
{
    [SerializeField] private PersistentId persistentId;
    [SerializeField] private Health health;
    
    public string Id => persistentId.Id;
    
    public DestructibleSaveData CaptureState()
    {
        return new DestructibleSaveData
        {
            id = Id,
            currentHealth = health.CurrentHealth,
            isDestroyed = !health.IsAlive
        };
    }

    public void ResetState()
    {
        RestoreState(health.MaxHealth, false);
    }
    
    public void RestoreState(int currentHealth, bool isDestroyed)
    {
        health.RestoreHealth(currentHealth);
        gameObject.SetActive(!isDestroyed);
    }
}