using System;

namespace RTS.Events
{
    public static class CombatEvents
    {
        // C# event: broadcasts combat results to independent listeners.
        public static event Action<CombatEventData> OnDamageDealt;

        public static void RaiseDamageDealt(CombatEventData combatEventData)
        {
            OnDamageDealt?.Invoke(combatEventData);
        }
    }
    
}