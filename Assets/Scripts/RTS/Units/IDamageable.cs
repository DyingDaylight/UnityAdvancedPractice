using System;

namespace RTS.Units
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        int TakeDamage(int damage);
        
        event Action OnDied;
    }
}