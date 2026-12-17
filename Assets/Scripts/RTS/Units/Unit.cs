using UnityEngine;

namespace RTS.Units
{
    [RequireComponent(typeof(UnitMovement)), RequireComponent(typeof(Health))]
    public class Unit : MonoBehaviour, ITeamMember
    {
        [SerializeField] private Team team;
        [SerializeField] private UnitControl control;
        [SerializeField] private UnitConfig config;
        [SerializeField] private Health health;
        [SerializeField] private MeleeCombat combat;
        [SerializeField] private UnitMovement movement;
        [SerializeField] private GameObject selectionIndicator;

        public Team Team => team;
        public UnitControl Control => control;
        public UnitConfig Config => config;
        public Health Health => health;
        public UnitMovement Movement => movement;
        
        private void Awake()
        {
            health.Initialize(config.MaxHealth);
            movement.Initialize(config.MovementSpeed);
        }

        public void Initialize(Team team, UnitControl control)
        {
            this.team = team;
            this.control = control;
        }
        
        public void SetSelected(bool selected)
        {
            selectionIndicator.SetActive(selected);
        }
    }
}
