//using NUnit.Framework;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;

//using UnityEditor;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;
//using static UnityEditor.Progress;

[CreateAssetMenu(fileName = "LootTable", menuName = "Scriptable Objects/LootTable")]
public class LootTable : ScriptableObject
{
    //https://youtu.be/PVOVIxNxxeQ?si=MebGyyO7IILOteM6 for info on ScriptableObject use & https://on.unity.com/33PzcJR
    private RareItem[][] rareTable = new RareItem[5][];
    private Item reference = new Item();
    [SerializeField] private RareItem[] common;
    [SerializeField] private RareItem[] uncommon;
    [SerializeField] private RareItem[] rare;
    [SerializeField] private RareItem[] epic;
    [SerializeField] private RareItem[] legendary;

    void Awake()
    {

    }

    void OnEnable()
    {
        rareTable[0] = common;
        rareTable[1] = uncommon;
        rareTable[2] = rare;
        rareTable[3] = epic;
        rareTable[4] = legendary;
    }

    void OnDisable()
    {

    }

    public virtual GameObject dropItem() //please keep one table empty when using this
    {
        GameObject drop = null;
        float diceRoll = UnityEngine.Random.Range(0.0f, 1.0f);
        float total = 1.0f;
        for (int i = 0; i < rareTable.Length; i++)
        {
            if (rareTable[i].Length == 0)
            {
                total -= getRarity(i);
            }
        }
        if (diceRoll <= (reference.data.common / total))
        {
            int pick = UnityEngine.Random.Range(0, rareTable[0].Length);
            drop = rareTable[0][pick].getItem();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon) / total))
        {
            int pick = UnityEngine.Random.Range(0, rareTable[1].Length);
            drop = rareTable[1][pick].getItem();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare) / total))
        {
            int pick = UnityEngine.Random.Range(0, rareTable[2].Length);
            drop = rareTable[2][pick].getItem();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic) / total))
        {
            int pick = UnityEngine.Random.Range(0, rareTable[3].Length);
            drop = rareTable[3][pick].getItem();
        }
        else if (diceRoll <= ((reference.data.common + reference.data.uncommon + reference.data.rare + reference.data.epic + reference.data.legendary) / total))
        {
            int pick = UnityEngine.Random.Range(0, rareTable[4].Length);
            drop = rareTable[4][pick].getItem();
        }
        return drop;
    }

    // interesting way of using switch, it's kinda like rust! https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression
    private float getRarity(int rarity) => rarity switch
    {
        0 => reference.data.common,
        1 => reference.data.uncommon,
        2 => reference.data.rare,
        3 => reference.data.epic,
        4 => reference.data.legendary,
        _ => 0.0f
    };
}