using System;
using RTS.Units;

namespace RTS.Events
{
    public static class UnitEvents
    {
        // C# event: broadcasts unit deaths to independent gameplay systems.
        public static event Action<Unit> OnUnitDied;

        public static void RaiseUnitDied(Unit unit)
        {
            OnUnitDied?.Invoke(unit);
        }
    }
}