using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName ="KitchenObject_",menuName ="Scriptable Object/Kitchen Object")]
public class KitchenObject_SO : ScriptableObject
{
    public string KitchenObject_Name;
    public Sprite KitchenObject_Sprite;
    public Transform KitchenObject_Prefab;
    public string KitchenObject_Description;
}

