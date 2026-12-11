using UnityEngine;

public class UnitAnimationEvents : MonoBehaviour
{
    [SerializeField] private MeleeCombat meleeCombat;

    public void OnAttackImpact()
    {
        meleeCombat.ApplyAttackDamage();
    }
}
