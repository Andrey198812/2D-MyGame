
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelComponent : MonoBehaviour
{
    [SerializeField] private string _nextLevel;

    public void NextLevel()
    {
        if (string.IsNullOrEmpty(_nextLevel))
        {
            Debug.LogError("Имя следующей сцены не указано в инспекторе!");
            return;
        }
       SceneManager.LoadScene(_nextLevel);
    }

   
}
