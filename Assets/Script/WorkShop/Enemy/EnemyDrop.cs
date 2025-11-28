using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    public ItemDrop[] dropTable;

    public void DropLoot()
    {
        foreach (var drop in dropTable)
        {
            float roll = Random.value;
            if (roll <= drop.dropChance)
            {
                Instantiate(drop.itemPrefab, transform.position, Quaternion.identity);
                Debug.Log($"{gameObject.name} dropped {drop.itemPrefab.name}");
            }
        }
    }
}

