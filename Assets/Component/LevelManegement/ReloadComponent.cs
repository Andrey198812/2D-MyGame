using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadComponent : MonoBehaviour
{
    
    private static int _checkPointHp = 0;
    private static int _checkPointCoins = 0;
    private static int _checkPointSwords = 0;
    private static bool _isCheckPointSaved = false;

    private void Start()
    {
        var session = FindObjectOfType<GameSession>();

        if (session != null)
        {
           
            if (!_isCheckPointSaved)
            {
                _checkPointHp = session.Data.Hp;

               
                _checkPointCoins = session.Data.Inventory.Count("Coin");
                _checkPointSwords = session.Data.Inventory.Count("Sword");

                _isCheckPointSaved = true;
            }
           
            else
            {
                session.Data.Hp = _checkPointHp;

             
                int currentCoins = session.Data.Inventory.Count("Coin");
                if (currentCoins > 0) session.Data.Inventory.Remove("Coin", currentCoins);

                int currentSwords = session.Data.Inventory.Count("Sword");
                if (currentSwords > 0) session.Data.Inventory.Remove("Sword", currentSwords);

               
                if (_checkPointCoins > 0) session.Data.Inventory.Add("Coin", _checkPointCoins);
                if (_checkPointSwords > 0) session.Data.Inventory.Add("Sword", _checkPointSwords);
            }
        }
    }

    public void ReloadLevel()
    {
        Debug.Log("<color=red>ReloadLevel ÂÛÇÂÀÍ!</color>");
        Invoke(nameof(LoadSceneDelayed), 0.1f);
    }

    private void LoadSceneDelayed()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}