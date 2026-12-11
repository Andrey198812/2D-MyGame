using UnityEngine;


public class PlayerScore : MonoBehaviour
{
    private GameSession _session;
    private int _totalScore = 0;

    private void Awake()
    {
        _session = FindObjectOfType<GameSession>();
    }

    public int TotalCoins => _session != null ? _session.Data.Inventory.Count("Coin") : 0;
    public int TotalScore => _totalScore;

    public void CollectCoin(int value)
    {
        _totalScore += value;
        if (_session != null)
        {
            _session.Data.Inventory.Add("Coin", value);
            Debug.Log($"Собрано монет: {TotalCoins}");
        }
    }

    public void RemoveCoins(int amount)
    {
        if (_session != null)
        {
            _session.Data.Inventory.Remove("Coin", amount);
        }
    }
}