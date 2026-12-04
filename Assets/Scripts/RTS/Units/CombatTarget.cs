using UnityEngine;

namespace RTS.Units
{
    public readonly struct CombatTarget
    {
        public IDamageable Damageable { get; }
        public Transform Transform { get; }

        public CombatTarget(IDamageable damageable, Transform position)
        {
            Damageable = damageable;
            Transform = position;
        }
    }
}