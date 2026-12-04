namespace RTS.Events
{
    public readonly struct CombatEventData
    {
        public string AttackerName { get;  }
        public string TargetName { get;  }
        public int Damage { get;  }
        public bool IsFatal { get;  }

        public CombatEventData(string attackerName, string targetName, int damage, bool isFatal)
        {
            AttackerName = attackerName;
            TargetName = targetName;
            Damage = damage;
            IsFatal = isFatal;
        }
    }
}