using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "Def/DefsFacade", fileName = "DefsFacade")]
public class DefsFacade : ScriptableObject
{
    [SerializeField] private InventoryClassDef _items;

    public InventoryClassDef Items => _items;
    
        

        
    

    private static DefsFacade _instance;
    public static DefsFacade I => _instance == null ? LoadDefs() : _instance ;

    private static DefsFacade LoadDefs()
    {
       return  _instance = Resources.Load<DefsFacade>("DefsFacade");
    }
}
