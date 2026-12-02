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

        public bool TryMoveUnits(IReadOnlyCollection<ControllableUnit> units,
            Vector3 destination, bool append)
        {
            List<ControllableUnit> orderedUnits = new(units);
            
            if (!TryCalculateDestinations(orderedUnits, destination, append, out List<Vector3> destinations))
                return false;
            
            for (int i = 0; i < orderedUnits.Count; i++)
            {
                UnitMovement movement = orderedUnits[i].Movement;

                if (append)
                    movement.AddWaypoint(destinations[i]);
                else
                    movement.SendTo(destinations[i]);
            }
            
            return true;
        }
        
        public bool TryCalculateDestinations(IReadOnlyList<ControllableUnit> units,
            Vector3 target, bool append, out List<Vector3> destinations)
        {
            destinations = new List<Vector3>(units.Count);
            
            if (units.Count == 0)
                return false;
            
            Vector3? center = GetValidNavMeshPoint(target);
            
            if (!center.HasValue)
                return false;
            
            List<Vector3> formationPositions = FormationCalculator.CalculatePositions(center.Value,
                units.Count, formationSpacing);

            Vector3?[] assignedPositions = new Vector3?[units.Count];
            List<Vector3> occupiedPositions = new List<Vector3>();

            for (int i = 0; i < units.Count; i++)
            {
                Vector3? position = TryGetFormationPosition(formationPositions[i], units[i], occupiedPositions, append);

                if (!position.HasValue)
                    continue;

                assignedPositions[i] = position.Value;
                occupiedPositions.Add(position.Value);
            }
            
            for (int i = 0; i < units.Count; i++) 
            {
                if (assignedPositions[i].HasValue)
                    continue;

                Vector3? position = FindAlternativePosition(formationPositions[i], units[i], occupiedPositions, append);
                
                if (!position.HasValue)
                    return false;
                
                assignedPositions[i] = position.Value;
                occupiedPositions.Add(position.Value);
            }
            
            foreach (Vector3? position in assignedPositions)
                destinations.Add(position.Value);
            
            return true;
        }
        
        public bool TryCalculatePreviewPath(ControllableUnit unit, Vector3 target, bool append, NavMeshPath previewPath)
        {
            UnitMovement movement = unit.Movement;
            
            return append 
                ? movement.TryCalculatePath(movement.GetLastPlannedPosition(), target, previewPath)
                : movement.TryCalculatePath(target, previewPath);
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

        private Vector3? TryGetFormationPosition(Vector3 candidate, ControllableUnit unit,
            IReadOnlyList<Vector3> occupiedPositions, bool append)
        {
            Vector3? position = GetValidNavMeshPoint(candidate);
            
            if (!position.HasValue)
                return null;
            
            if (!HasEnoughSpace(position.Value, occupiedPositions))
                return null;
            
            bool pathValid = append 
                    ? unit.Movement.TryCalculatePath(unit.Movement.GetLastPlannedPosition(), 
                        position.Value, path) 
                    : unit.Movement.TryCalculatePath(position.Value, path);
            
            if (!pathValid)
                return null;
            
            return position;
        }
        
        private Vector3? FindAlternativePosition(Vector3 desiredPosition, ControllableUnit unit, List<Vector3> occupiedPositions,
            bool append)
        {
            Vector3? position = TryGetFormationPosition(desiredPosition, unit, occupiedPositions, append);
            
            if (position.HasValue)
                return position;

            for (float radius = adaptationStep; radius < adaptationRadius; radius += adaptationStep)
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