using System.Collections.Generic;
using RTS.Units;
using UnityEngine;
using UnityEngine.AI;

namespace RTS.Systems
{
    public class MovementController : MonoBehaviour
    {
        [SerializeField, Min(0.01f)]
        private float formationSpacing = 1.5f;
        
        [SerializeField, Min(0.01f)]
        private float minUnitSpacing = 1.2f;

        [SerializeField, Min(0.01f)]
        private float navMeshSearchRadius = 0.5f;

        [SerializeField, Min(0.1f)] private float adaptationRadius = 3f;
        [SerializeField, Min(0.1f)] private float adaptationStep = 0.5f;
        
        private NavMeshPath path;
        
        private void Awake()
        {
            path = new NavMeshPath();
        }

        public bool TryMoveUnits(IReadOnlyCollection<Unit> units,
            Vector3 destination, bool append)
        {
            List<Unit> orderedUnits = new(units);
            
            if (!TryCalculateDestinations(orderedUnits, destination, append, out List<FormationDestination> destinations))
                return false;
            
            for (int i = 0; i < orderedUnits.Count; i++)
            {
                Unit unit = orderedUnits[i];
                UnitMovement movement = unit.Movement;

                bool shouldAppend = append && !HasAttackOrder(unit);
                
                if (unit.TryGetComponent<MeleeCombat>(out var combat))
                    combat.ClearAttackTarget();
                
                if (shouldAppend)
                    movement.AddWaypoint(destinations[i].Position);
                else
                    movement.SendTo(destinations[i].Position);
            }
            
            return true;
        }
        
        public bool TryCalculateDestinations(IReadOnlyList<Unit> units,
            Vector3 target, bool append, out List<FormationDestination> destinations)
        {
            destinations = new List<FormationDestination>(units.Count);
            
            if (units.Count == 0)
                return false;
            
            Vector3? center = GetValidNavMeshPoint(target);
            
            if (!center.HasValue)
                return false;
            
            List<Vector3> formationPositions = FormationCalculator.CalculatePositions(center.Value,
                units.Count, formationSpacing);

            FormationDestination?[] assignedPositions = new FormationDestination?[units.Count];
            List<Vector3> occupiedPositions = new List<Vector3>();

            for (int i = 0; i < units.Count; i++)
            {
                FormationDestination? destination = TryGetFormationPosition(formationPositions[i], units[i], occupiedPositions, append);

                if (!destination.HasValue)
                    continue;

                assignedPositions[i] = destination.Value;
                occupiedPositions.Add(destination.Value.Position);
            }
            
            for (int i = 0; i < units.Count; i++) 
            {
                if (assignedPositions[i].HasValue)
                    continue;

                FormationDestination? destination = FindAlternativePosition(formationPositions[i], units[i], occupiedPositions, append);
                
                if (!destination.HasValue)
                    return false;
                
                assignedPositions[i] = destination.Value;
                occupiedPositions.Add(destination.Value.Position);
            }
            
            foreach (FormationDestination? destination in assignedPositions)
                destinations.Add(destination.Value);
            
            return true;
        }
        
        private Vector3? GetValidNavMeshPoint(Vector3 rawPoint)
        {
            if (NavMesh.SamplePosition(rawPoint, out NavMeshHit hit, navMeshSearchRadius,
                    NavMesh.AllAreas))
            {
                return hit.position; 
            }

            return null;
        }

        private bool HasEnoughSpace(Vector3 position, IReadOnlyList<Vector3> occupiedPositions) 
        {
            foreach (Vector3 occupiedPosition in occupiedPositions)
            {
                if (Vector3.Distance(position, occupiedPosition) < minUnitSpacing)
                    return false;
            }
            
            return true;
        }

        private FormationDestination? TryGetFormationPosition(Vector3 candidate, Unit unit,
            IReadOnlyList<Vector3> occupiedPositions, bool append)
        {
            Vector3? position = GetValidNavMeshPoint(candidate);
            
            if (!position.HasValue)
                return null;
            
            if (!HasEnoughSpace(position.Value, occupiedPositions))
                return null;
            
            bool shouldAppend = append && !HasAttackOrder(unit);
            
            bool pathValid = shouldAppend 
                    ? unit.Movement.TryCalculatePath(unit.Movement.GetLastPlannedPosition(), 
                        position.Value, path) 
                    : unit.Movement.TryCalculatePath(position.Value, path);
            
            if (!pathValid)
                return null;
            
            return new FormationDestination(position.Value, path.corners);
        }

        private bool HasAttackOrder(Unit unit)
        {
            return unit.TryGetComponent<MeleeCombat>(out var combat) && combat.HasAttackOrder;
        }
        
        private FormationDestination? FindAlternativePosition(Vector3 desiredPosition, Unit unit, List<Vector3> occupiedPositions,
            bool append)
        {
            FormationDestination? position;

            for (float radius = adaptationStep; radius <= adaptationRadius; radius += adaptationStep)
            {
                int stepsOnRadius = Mathf.CeilToInt(2 * Mathf.PI * radius / adaptationStep);

                for (int i = 0; i < stepsOnRadius; i++)
                {
                    float angle = 2 * Mathf.PI * i / stepsOnRadius;
                    
                    Vector3 offset = new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
                    
                    position = TryGetFormationPosition(desiredPosition + offset, unit, occupiedPositions, append);
                    
                    if (position.HasValue)
                        return position;
                }
            }
            
            return null;
        }

    }
}