using System;
using System.Collections.Generic;
using RTS.Units;
using UnityEngine;

namespace RTS.Systems
{
    public class UnitRegistry : MonoBehaviour
    {
        [SerializeField] private List<Unit> initialUnits = new();
    
        private readonly HashSet<Unit> units = new();

        public IReadOnlyCollection<Unit> Units => units;
    
        public event Action<Unit> UnitRegistered;
        public event Action<Unit> UnitUnregistered;

        private void Awake()
        {
            foreach (Unit unit in initialUnits)
                Register(unit);
        }
    
        public bool IsRegistered(Unit unit)
        {
            return units.Contains(unit);
        }

        public void Register(Unit unit)
        {
            if (unit == null)
                return;

            bool wasAdded = units.Add(unit);

            if (!wasAdded)
                return;
        
            UnitRegistered?.Invoke(unit);
        }

        public void Unregister(Unit unit)
        {
            bool wasRemoved = units.Remove(unit);
        
            if (!wasRemoved)
                return;
        
            UnitUnregistered?.Invoke(unit);
        }
    }
}
