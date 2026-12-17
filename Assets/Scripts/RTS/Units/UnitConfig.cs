using UnityEngine;

[CreateAssetMenu(fileName = "UnitConfig", menuName = "SO/RTS/Unit Config")]
public class UnitConfig : ScriptableObject
{
    [SerializeField]
    private string typeId = "";
    
    [Header("Health")]
    [SerializeField, Min(1)]
    private int maxHealth = 100;
    
    [Header("Movement")]
    [SerializeField, Min(0.01f)]
    private float movementSpeed = 3.5f;

    [Header("Combat")]
    [SerializeField, Min(1)]
    private int attackDamage = 10;
    
    [SerializeField, Min(0.01f)]
    private float attackRange = 1.5f;
    
    [SerializeField, Min(0.01f)]
    private float minAttackRate = 0.9f;
    
    [SerializeField, Min(0.01f)]
    private float maxAttackRate = 1.1f;
    
    public string TypeId => typeId;
    public int MaxHealth => maxHealth;
    public float MovementSpeed => movementSpeed;
    public int AttackDamage => attackDamage;
    public float AttackRange => attackRange;

    public float GetRandomAttackRate()
    {
        return Random.Range(minAttackRate, maxAttackRate);
    }

    private void OnValidate()
    {
        maxAttackRate = Mathf.Max(minAttackRate, maxAttackRate);
    }
}
