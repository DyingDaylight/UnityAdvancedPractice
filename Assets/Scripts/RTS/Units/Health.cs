using System;
using RTS.Units;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    
    private int currentHealth;
    
    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsAlive => currentHealth > 0;
    
    // C# event: allows UI to update health without coupling Health to visualization.
    public event Action<int, int> OnHealthChanged;

    // C# event: notifies gameplay systems about the actual damage taken.
    public event Action<int> OnDamaged;

    // C# event: allows other systems to handle death independently of Health.
    public event Action OnDied;
    
    void Awake()
    {
        Initialize(maxHealth); 
    }

    public void Initialize(int maxHealth)
    {
        this.maxHealth = Mathf.Max(1, maxHealth);
        currentHealth = this.maxHealth;
    }
    
    public int TakeDamage(int damage)
    {
        int actualDamage = 0;
        
        if (!IsAlive)
            return actualDamage;
        
        if (damage <= 0)
            return actualDamage;
        
        int newHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);

        if (newHealth != currentHealth)
        {
            actualDamage = currentHealth - newHealth;
            currentHealth = newHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            OnDamaged?.Invoke(actualDamage);
        }
        
        if (!IsAlive)
            OnDied?.Invoke();

        return actualDamage;
    }
    
    public void RestoreHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}
