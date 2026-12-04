using UnityEngine;

namespace RTS.Units
{
    public readonly struct CombatTarget
    {
        public string Name { get; }
        public IDamageable Damageable { get; }
        public Transform Transform { get; }

        public CombatTarget(string name, IDamageable damageable, Transform transform)
        {
            Name = name;
            Damageable = damageable;
            Transform = transform;
        }
    }
}