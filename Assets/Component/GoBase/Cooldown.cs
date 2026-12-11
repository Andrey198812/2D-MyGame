using UnityEngine;

public class Cooldown : MonoBehaviour
{
    private float _remainingTime;

    public bool IsReady()
    {
        return _remainingTime <= 0;
    }

    private void Update()
    {
        if (_remainingTime > 0)
        {
            _remainingTime -= Time.deltaTime;
        }
    }

   
    public void ResetCooldown(float cooldownTime)
    {
        _remainingTime = cooldownTime;
    }
}