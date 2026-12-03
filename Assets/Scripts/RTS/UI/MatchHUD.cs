using RTS.Systems;
using TMPro;
using UnityEngine;

public class MatchHUD : MonoBehaviour
{
    [SerializeField] private MatchManager matchManager;

    [SerializeField] private TMP_Text playerCountText;
    [SerializeField] private TMP_Text enemyCountText;

    [SerializeField] private GameObject matchResultPanel;
    [SerializeField] private TMP_Text matchResultText;

    [SerializeField] private Color victoryColor;
    [SerializeField] private Color defeatColor;

    private void OnEnable()
    {
        matchManager.OnUnitCountsChanged += UpdateUnitCounts;
        matchManager.OnMatchStateChanged += UpdateMatchState;
        
        UpdateUnitCounts(matchManager.PlayerCount, matchManager.EnemyCount);
        UpdateMatchState(matchManager.State);
    }

    private void OnDisable()
    {
        matchManager.OnUnitCountsChanged -= UpdateUnitCounts;
        matchManager.OnMatchStateChanged -= UpdateMatchState;
    }
    
    private void UpdateUnitCounts(int playerCount, int enemyCount)
    {
        playerCountText.text = $"Player: {playerCount}";
        enemyCountText.text = $"Enemy: {enemyCount}";
    }

    private void UpdateMatchState(MatchState matchState)
    {
        switch (matchState)
        {
            case MatchState.InProgress:
                matchResultPanel.SetActive(false);
                break;
            
            case MatchState.Defeat:
                matchResultPanel.SetActive(true);
                matchResultText.text = "Defeat";
                matchResultText.color = defeatColor;
                break;
            
            case MatchState.Victory:
                matchResultPanel.SetActive(true);
                matchResultText.text = "Victory";
                matchResultText.color = victoryColor;
                break;
        }
    }
}
