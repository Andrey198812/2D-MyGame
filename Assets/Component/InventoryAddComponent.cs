using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryAddComponent : MonoBehaviour
{
   [InventoryId] [SerializeField] private string _id;
    [SerializeField] private int _count;

    public void Add(GameObject go)
    {
        var hero = go.GetComponent<Hero>();
        if (hero != null)

        {
            hero.AddInventory(_id, _count);
        }
    }
    public void AddToCurrentPlayer()
    {
        var hero = GameObject.FindObjectOfType<Hero>();
        if (hero != null)
        {
            Debug.Log($"<color=cyan>МЕТОД ВЫЗВАН! Предмет: {_id}, Количество: {_count}</color>");
            hero.AddInventory(_id, _count);
            Destroy(gameObject);
        }
    }
}
