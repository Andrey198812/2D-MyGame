using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



public class DamageComponent : MonoBehaviour
{
    [SerializeField] private int _damage;

    public void ApplyDamage(GameObject target)
    {
        var healthComponent = target.GetComponent<HealthComponent>();

        if (healthComponent != null)
        {
            healthComponent.ApplyDamage(_damage);
        }
    }

    public void ApplyDamageToCurrentPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            ApplyDamage(player); 
        }
    }
}

