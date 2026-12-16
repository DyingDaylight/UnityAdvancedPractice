using System;
using System.Collections.Generic;
using RTS.Units;
using UnityEngine;

namespace RTS.Systems
{
    public class SelectionManager : MonoBehaviour
    {
        [SerializeField] private UnitRegistry unitRegistry;
    
        private readonly HashSet<Unit> selectedUnits = new();
    
        public IReadOnlyCollection<Unit> SelectedUnits => selectedUnits;
    
        public event Action SelectionChanged;

        private void OnEnable()
        {
            unitRegistry.UnitUnregistered += HandleUnitUnregistered;
        }

        private void OnDisable()
        {
            unitRegistry.UnitUnregistered -= HandleUnitUnregistered;
        }
    
        public void ToggleSelection(Unit unit)
        {
            bool changed;

            if (IsSelected(unit))
                changed = DeselectUnit(unit);
            else
                changed = SelectUnit(unit);

            if (changed)
                SelectionChanged?.Invoke();
        }
    
        public void AddToSelection(IEnumerable<Unit> units)
        {
            bool changed = false;

            foreach (Unit unit in units)
            {
                if (SelectUnit(unit))
                    changed = true;
            }

            if (changed)
                SelectionChanged?.Invoke();
        }

        public void ClearSelection()
        {
            if (selectedUnits.Count == 0)
                return;

            foreach (Unit unit in selectedUnits)
            {
                if (unit != null)
                    unit.SetSelected(false);
            }

            selectedUnits.Clear();

            SelectionChanged?.Invoke();
        }
    
        public void ReplaceSelection(Unit unit)
        {
            ReplaceSelection(new[] { unit });
        }
    
        public void ReplaceSelection(IEnumerable<Unit> units)
        {
            HashSet<Unit> newSelection = new(units);
            List<Unit> unitsToDeselect = new();

            foreach (Unit unit in selectedUnits)
            {
                if (!newSelection.Contains(unit))
                    unitsToDeselect.Add(unit);
            }

            bool changed = false;

            foreach (Unit unit in unitsToDeselect)
            {
                if (DeselectUnit(unit))
                    changed = true;
            }

            foreach (Unit unit in newSelection)
            {
                if (SelectUnit(unit))
                    changed = true;
            }

            if (changed)
                SelectionChanged?.Invoke();
        }
    
        private bool IsSelected(Unit unit)
        {
            return selectedUnits.Contains(unit);
        }
    
        private void HandleUnitUnregistered(Unit unit)
        {
            RemoveFromSelection(unit);
        }

        private bool SelectUnit(Unit unit)
        {
            if (!CanSelect(unit))
                return false;
        
            if (!unitRegistry.IsRegistered(unit))
                return false;
        
            bool added = selectedUnits.Add(unit);

            if (!added)
                return false;

            unit.SetSelected(true);

            return true;
        }

        private bool DeselectUnit(Unit unit)
        {
            if (unit == null)
                return false;
        
            bool removed = selectedUnits.Remove(unit);

            if (!removed)
                return false;

            unit.SetSelected(false);

            return true;
        }
    
        private void RemoveFromSelection(Unit unit)
        {
            if (DeselectUnit(unit))
                SelectionChanged?.Invoke();
        }
        
        private bool CanSelect(Unit unit)
        {
            return unit != null
                   && unit.Team == Team.Player
                   && unit.Control == UnitControl.Player
                   && unitRegistry.IsRegistered(unit) 
                   && unit.Health.IsAlive;
        }
    }
}
