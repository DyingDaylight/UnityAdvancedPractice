namespace RTS.Units
{
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(int damage);
    }
}