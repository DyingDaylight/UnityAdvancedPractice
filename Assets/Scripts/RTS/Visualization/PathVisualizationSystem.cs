using System;
using System.Collections.Generic;
using System.Linq;
using RTS.Systems;
using RTS.Units;
using UnityEngine;
using UnityEngine.AI;

namespace RTS.Visualization
{
    public class PathVisualizationSystem : MonoBehaviour
    {
        [SerializeField] 
        private SelectionManager selectionManager;
        [SerializeField]
        private UnitPathView pathViewPrefab;
        [SerializeField]
        private MovementController movementController;
        [SerializeField] private DestinationMarker invalidDestination;
        [SerializeField] private Color invalidColor = Color.red;

        private readonly Dictionary<ControllableUnit, UnitPathView> pathViews = new();
        private NavMeshPath queuedNavMeshPath;
        private NavMeshPath previewNavMeshPath;
        
        private void OnEnable()
        {
            selectionManager.SelectionChanged += SynchronizeViews;
            SynchronizeViews();
        }

        private void OnDisable()
        {
            selectionManager.SelectionChanged -= SynchronizeViews;
            ClearViews();
            invalidDestination.Hide();
        }

        private void Awake()
        {
            queuedNavMeshPath = new NavMeshPath();
            previewNavMeshPath = new NavMeshPath();
            
            invalidDestination.SetColor(invalidColor);
            invalidDestination.Hide();
        }

        private void LateUpdate()
        {
            UpdateActivePaths();
            UpdateQueuedPaths();
        }

        public void ShowPreview(Vector3 target, bool append)
        {
            invalidDestination.Hide();
            
            List<ControllableUnit> units = new(selectionManager.SelectedUnits);

            if (!movementController.TryCalculateDestinations(units, target, append, out List<Vector3> destinations))
            {
                ShowInvalidDestination(target);
                return;
            }

            for (int i = 0; i < units.Count; i++)
            {
                ControllableUnit unit = units[i];
                UnitPathView pathView = pathViews[unit];

                if (movementController.TryCalculatePreviewPath(unit, destinations[i], append, previewNavMeshPath))
                {
                    pathView.ShowPreviewPath(previewNavMeshPath.corners);
                }
                else
                {
                    ShowInvalidDestination(target);
                    return;
                }
            }
        }

        public void ClearPreview()
        {
            invalidDestination.Hide();
            
            foreach (UnitPathView pathView in pathViews.Values)
                pathView.ClearPreviewPath();
        }
        
        private void ShowInvalidDestination(Vector3 target)
        {
            ClearPreview();

            invalidDestination.Show(target);
        }

        private void SynchronizeViews()
        {
            RemoveDeselectedViews();
            AddSelectedViews();
        }

        private void AddSelectedViews()
        {
            foreach (ControllableUnit unit in selectionManager.SelectedUnits)
            {
                if (pathViews.ContainsKey(unit))
                    continue;
                
                UnitPathView pathView = Instantiate(pathViewPrefab, transform);
                pathViews.Add(unit, pathView);
            }
        }

        private void RemoveDeselectedViews()
        {
            List<ControllableUnit> unitsToRemove = new List<ControllableUnit>();

            foreach (ControllableUnit unit in pathViews.Keys)
            {
                if (!selectionManager.SelectedUnits.Contains(unit))
                    unitsToRemove.Add(unit);
            }

            foreach (ControllableUnit unit in unitsToRemove)
            {
                Destroy(pathViews[unit].gameObject);
                pathViews.Remove(unit);
            }
        }

        private void UpdateActivePaths()
        {
            foreach (var pair in pathViews)
            {
                ControllableUnit unit = pair.Key;
                UnitPathView pathView = pair.Value;
                
                if (unit.Movement.TryGetActivePath(out Vector3[] points))
                    pathView.ShowActivePath(points);
                else
                    pathView.ClearActivePath();
            }
        }

        private void UpdateQueuedPaths()
        {
            foreach (var pair in pathViews)
            {
                ControllableUnit unit = pair.Key;
                UnitPathView pathView = pair.Value;

                Vector3[] waypoints = unit.Movement.GetQueuedWaypoints();

                if (waypoints.Length == 0)
                {
                    pathView.ClearQueuedPath();
                    continue;
                }
                
                pathView.ShowQueuedMarkers(waypoints);
                
                List<Vector3[]> segments = new List<Vector3[]>();
                
                if (!unit.Movement.TryGetActiveDestination(out Vector3 start))
                    start = waypoints[0];

                foreach (Vector3 destination in waypoints)
                {
                    if (unit.Movement.TryCalculatePath(start, destination, queuedNavMeshPath))
                    {
                        segments.Add(queuedNavMeshPath.corners);
                    }   
                    
                    start = destination;
                }
                
                pathView.ShowQueuedPath(segments.ToArray());
            }
        }
        
        private void ClearViews()
        {
            foreach (UnitPathView pathView in pathViews.Values)
                Destroy(pathView.gameObject);
            
            pathViews.Clear();
        }
    }
}