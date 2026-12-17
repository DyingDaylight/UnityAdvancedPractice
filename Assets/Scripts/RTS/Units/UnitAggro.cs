using System;
using UnityEngine;

namespace RTS.Units
{
    public class UnitAggro : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Unit unit;
        [SerializeField] private MeleeCombat combat;
        
        [Header("Settings")]
        [SerializeField, Min(0.01f)] private float detectionRange = 5f;
        [SerializeField, Min(0.01f)] private float detectionInterval = 0.25f;
        
        private float nextDetectionTime;
        

        private void Start()
        {
            enabled = unit.Control == UnitControl.AI;
        }

        private void Update()
        {
            if (!IsIdle())
                return;
            
            if (Time.time < nextDetectionTime)
                return;
            
            nextDetectionTime = Time.time + detectionInterval;

            CombatTarget? target = combat.FindClosestTarget(detectionRange);
            
            if (target.HasValue)
                combat.SetAttackTarget(target.Value);
        }

        private bool IsIdle()
        {
            return unit.Health.IsAlive && !combat.HasAttackOrder && !unit.Movement.HasMoveOrder;
        }
    }
}