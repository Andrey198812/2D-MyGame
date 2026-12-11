using Assets.Creatures.Mobs;
using System.Collections.Generic;
using UnityEngine;

public class TotemGroup : MonoBehaviour
{
    [SerializeField] private List<ShootingTrapAI> _totems = new List<ShootingTrapAI>();

    [Header("Group Settings")]
    [SerializeField] private Cooldown _groupCooldown;
    [SerializeField] private float _groupCooldownTime = 1f;

    private int _currentIndex = 0;

    private void Update()
    {
     

        if (_totems.Count == 0 || _groupCooldown == null)
        {
            Debug.Log($"[Group] Ранний выход: count={_totems.Count}, cooldown={(_groupCooldown == null ? "NULL" : "ок")}");
            return;
        }

       
        bool canShoot = false;
        foreach (var totem in _totems)
        {
            if (totem != null && totem.CanSeePlayer())
            {
                canShoot = true;
                break;
            }
        }

        if (!canShoot || !_groupCooldown.IsReady()) return;

       
        int start = _currentIndex;
        int count = _totems.Count;
        int idx = -1;

        for (int i = 0; i < count; i++)
        {
            int candidate = (start + i) % count;
            if (_totems[candidate] != null)
            {
                idx = candidate;
                _currentIndex = (candidate + 1) % count; 
                break;
            }
        }

        if (idx != -1)
        {
            Debug.Log($"[Group] Выстрел: index={idx}, totem={_totems[idx].name} время={Time.time:F2}");
            _totems[idx].ForceShoot();
            _groupCooldown.ResetCooldown(_groupCooldownTime);
        }
    }
}