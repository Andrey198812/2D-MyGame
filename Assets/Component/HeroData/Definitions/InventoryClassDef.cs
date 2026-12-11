using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(menuName = "Def/InventiryItem", fileName = "InventoryItem")] 

public class InventoryClassDef : ScriptableObject
{
    [SerializeField] private ItemDef[] _item;

    public ItemDef Get(string id)
    {
        foreach (var itemDef in _item)
        {
            if (itemDef.Id == id)
                return itemDef;
        }
        return default;
    }
#if UNITY_EDITOR
    public ItemDef[] ItemsForEditor =>  _item;
#endif
}

[Serializable]
public struct ItemDef
{
    [SerializeField] private string _id;

    public string Id => _id;

    public bool isVoid => string.IsNullOrEmpty(_id); 
}