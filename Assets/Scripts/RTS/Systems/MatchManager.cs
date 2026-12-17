using System;
using System.Linq;
using RTS.Systems;
using RTS.Units;
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    [SerializeField] private UnitRegistry unitRegistry;
    
    private int playerCount = 0;
    private int enemyCount = 0;
    private MatchState state = MatchState.InProgress;
    private bool isInitialized = false;
    private bool isUpdateSuspended = false;
    
    public int PlayerCount => playerCount;
    public int EnemyCount => enemyCount;
    public MatchState State => state;

    // C# event: notifies listeners when living unit counts change.
    public event Action<int, int> OnUnitCountsChanged;
    // C# event: notifies listeners when the match state changes.
    public event Action<MatchState> OnMatchStateChanged;

    private void OnEnable()
    {
        unitRegistry.UnitRegistered += HandleUnitChange;
        unitRegistry.UnitUnregistered += HandleUnitChange;
    }

    private void OnDisable()
    {
        unitRegistry.UnitRegistered -= HandleUnitChange;
        unitRegistry.UnitUnregistered -= HandleUnitChange;
    }
    
    private void Start()
    {
        isInitialized = true;
        HandleUnitChange(null);
    }
    
    public void SuspendUpdates()
    {
        isUpdateSuspended = true;
    }

    public void ResumeAndReevaluate()
    {
        isUpdateSuspended = false;

        state = MatchState.InProgress;
        OnMatchStateChanged?.Invoke(state);

        HandleUnitChange(null);
    }
    
    private void HandleUnitChange(Unit _)
    {
        if (!isInitialized || isUpdateSuspended)
            return;
        
        int newPlayerCount = unitRegistry.Units.Count(u => u.Team == Team.Player);
        int newEnemyCount = unitRegistry.Units.Count(u => u.Team == Team.Enemy);

        if (newPlayerCount != playerCount || newEnemyCount != enemyCount)
        {
            playerCount = newPlayerCount;
            enemyCount = newEnemyCount;
            
            OnUnitCountsChanged?.Invoke(playerCount, enemyCount);
        }

        EvaluateMatchState();
    }

    private void EvaluateMatchState()
    {
        if (state != MatchState.InProgress)
            return;
        
        if (playerCount == 0)
            state = MatchState.Defeat;
        else if (enemyCount == 0)
            state = MatchState.Victory;
        else
            return;
        
        OnMatchStateChanged?.Invoke(state);
    }
    
}
