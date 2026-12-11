using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData 

{
    [SerializeField] public InventoryData _inventory;

    public InventoryData Inventory => _inventory;

    public int MaxHp;
    public int Hp;
    public bool IsArmed;
   // public int SwordAmount;

    
}
