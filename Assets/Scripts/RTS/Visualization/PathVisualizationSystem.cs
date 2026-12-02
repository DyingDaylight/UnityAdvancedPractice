using System;
using System.Collections.Generic;
using System.Linq;
using RTS.Systems;
using RTS.Units;
using UnityEngine;

namespace RTS.Visualization
{
    public class PathVisualizationSystem : MonoBehaviour
    {
        [SerializeField] 
        private SelectionManager selectionManager;
        [SerializeField]
        private UnitPathView pathViewPrefab;

        private readonly Dictionary<ControllableUnit, UnitPathView> pathViews = new();

        private void OnEnable()
        {
            selectionManager.SelectionChanged += SynchronizeViews;
            SynchronizeViews();
        }

        private void OnDisable()
        {
            selectionManager.SelectionChanged -= SynchronizeViews;
            ClearViews();
        }

        private void LateUpdate()
        {
            UpdateActivePaths();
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

        private void ClearViews()
        {
            foreach (UnitPathView pathView in pathViews.Values)
                Destroy(pathView.gameObject);
            
            pathViews.Clear();
        }
    }
}