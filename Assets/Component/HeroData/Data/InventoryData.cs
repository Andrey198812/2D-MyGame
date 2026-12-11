using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class InventoryData 
{
    [SerializeField] private List<InventoryItemData> _inventory = new List<InventoryItemData> ();

    public delegate void OnInventoryChanged(string id, int value);
    public OnInventoryChanged OnChanged;
    public void Add(string id, int value)
    {
        if (value <= 0) return;

        var itemDef = DefsFacade.I.Items.Get(id);

        if (itemDef.isVoid)
        {
            Debug.LogError($"ОШИБКА: Предмет {id} не найден в DefsFacade!");
            return;
        }

        var item = GetItem(id);
        if (item == null)
        {
            item = new InventoryItemData(id);
            item.Value = value;
            _inventory.Add(item);

           
            OnChanged?.Invoke(id, Count(id));

            Debug.Log($"Добавлен новый предмет: {id}");
        }
        else
        {
            item.Value += value;

           
            OnChanged?.Invoke(id, Count(id));

            Debug.Log($"Увеличен предмет: {id}. Теперь: {item.Value}");
        }
    }

    public void Remove(string id, int value)
    {
        var itemDef = DefsFacade.I.Items.Get(id);

        if (itemDef.isVoid) return;


        var item = GetItem(id);

        if (item == null) return;

        item.Value -= value;
        if(item.Value <= 0)
        {
            _inventory.Remove(item);
        }
        OnChanged?.Invoke(id, Count(id));
    }

    internal int Count(string id)
    {
        var count = 0;
        foreach (var item in _inventory)
        {
            Debug.Log($"Проверяю предмет: {item.Id}, ищу: {id}"); 
            if (item.Id == id)
                count += item.Value;
        }
        return count;
    }

    private InventoryItemData GetItem(string id)
    {
        foreach (var itemData in _inventory)
        {
            if (itemData.Id == id)
            {
                return itemData;
            }
        }
        return null; 
    }
}

[Serializable]
public class InventoryItemData
{
   [InventoryId] public string Id;
    public int Value;

    public InventoryItemData(string id) 
    {
        Id = id;
       
    }
}
