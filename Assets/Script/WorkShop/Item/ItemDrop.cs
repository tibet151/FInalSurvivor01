using UnityEngine;

[System.Serializable] // เพื่อให้โชว์ใน Inspector
public class ItemDrop
{
    public GameObject itemPrefab;
    [Range(0f, 1f)]
    public float dropChance;
}

