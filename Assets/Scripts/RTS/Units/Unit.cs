using UnityEngine;

namespace RTS.Units
{
    [RequireComponent(typeof(UnitMovement)), RequireComponent(typeof(Health))]
    public class Unit : MonoBehaviour, ITeamMember
    {
        [SerializeField] private Team team;
        [SerializeField] private Health health;
        [SerializeField] private UnitMovement movement;
        [SerializeField] private GameObject selectionIndicator;

        public Team Team => team;
        public Health Health => health;
        public UnitMovement Movement => movement;
        
        public void SetSelected(bool selected)
        {
            selectionIndicator.SetActive(selected);
        }
    }
}
