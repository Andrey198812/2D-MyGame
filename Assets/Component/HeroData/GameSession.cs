using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] private PlayerData _data;
    public PlayerData Data => _data;

    private int _startHp;

   
    private int _startCoins;
    private int _startSwords;

   
   

    private void Awake()
    {
        var sessions = FindObjectsOfType<GameSession>();
        if (sessions.Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

       
        _startHp = _data.Hp;

       
        _startCoins = _data.Inventory.Count("Coin");
        _startSwords = _data.Inventory.Count("Sword");
    }

    public void ResetToStart()
    {
        _data.Hp = _startHp;

       
        int currentCoins = _data.Inventory.Count("Coin");
        if (currentCoins > 0)
            _data.Inventory.Remove("Coin", currentCoins); 

        if (_startCoins > 0)
            _data.Inventory.Add("Coin", _startCoins); 

       
        int currentSwords = _data.Inventory.Count("Sword");
        if (currentSwords > 0)
            _data.Inventory.Remove("Sword", currentSwords);

        if (_startSwords > 0)
            _data.Inventory.Add("Sword", _startSwords);
    }
}