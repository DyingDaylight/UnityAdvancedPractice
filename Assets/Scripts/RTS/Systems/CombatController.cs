using System.Collections.Generic;
using RTS.Units;
using UnityEngine;

public class CombatController : MonoBehaviour
{
    public void AttackTarget(IEnumerable<Unit> units, CombatTarget target)
    {
        foreach (var unit in units)
        {
            if (!unit.Health.IsAlive)
                continue;
            
            if (unit.TryGetComponent<MeleeCombat>(out var combat))
                combat.SetAttackTarget(target);
        }
    }
}
