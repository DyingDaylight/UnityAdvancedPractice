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

        [Header("Update Settings")]
        [SerializeField, Min(0.01f)]
        private float queuedUpdateInterval = 0.1f;
        [SerializeField, Min(0.01f)]
        private float previewUpdateInterval = 0.05f;
        
        private readonly List<Vector3[]> queuedSegments = new();
        private readonly Dictionary<ControllableUnit, UnitPathView> pathViews = new();
        private NavMeshPath queuedNavMeshPath;
        
        private float nextQueuedUpdateTime;
        private float nextPreviewUpdateTime;
        private bool lastPreviewAppend;
        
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
            
            invalidDestination.SetColor(invalidColor);
            invalidDestination.Hide();
        }

        private void LateUpdate()
        {
            UpdateActivePaths();
            
            if (Time.time >= nextQueuedUpdateTime)
            {
                UpdateQueuedPaths();
                nextQueuedUpdateTime = Time.time + queuedUpdateInterval;
            }
        }

        public void ShowPreview(Vector3 target, bool append)
        {
            if (Time.time < nextPreviewUpdateTime && append == lastPreviewAppend)
                return;
            
            nextPreviewUpdateTime = Time.time + previewUpdateInterval;
            lastPreviewAppend = append;
            
            invalidDestination.Hide();
            
            List<ControllableUnit> units = new(selectionManager.SelectedUnits);

            if (!movementController.TryCalculateDestinations(units, target, append, out List<FormationDestination> destinations))
            {
                ShowInvalidDestination(target);
                return;
            }

            for (int i = 0; i < units.Count; i++)
            {
                UnitPathView pathView = pathViews[units[i]];

                pathView.ShowPreviewPath(destinations[i].PathCorners);
            }
        }

        public void ClearPreview()
        {
            nextPreviewUpdateTime = 0f;
            invalidDestination.Hide();
            
            foreach (UnitPathView pathView in pathViews.Values)
                pathView.ClearPreviewPath();
        }
        
        private void ShowInvalidDestination(Vector3 target)
        {
            ClearPreview();

            nextPreviewUpdateTime = Time.time + previewUpdateInterval;
            invalidDestination.Show(target);
        }

        private void SynchronizeViews()
        {
            RemoveDeselectedViews();
            AddSelectedViews();
            
            nextQueuedUpdateTime = 0f;
            nextPreviewUpdateTime = 0f;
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
                
                queuedSegments.Clear();
                
                if (!unit.Movement.TryGetActiveDestination(out Vector3 start))
                    start = waypoints[0];

                foreach (Vector3 destination in waypoints)
                {
                    if (unit.Movement.TryCalculatePath(start, destination, queuedNavMeshPath))
                    {
                        queuedSegments.Add(queuedNavMeshPath.corners);
                    }   
                    
                    start = destination;
                }
                
                pathView.ShowQueuedPath(queuedSegments);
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