using UnityEngine;

public class WorldItem : MonoBehaviour
{
    public ItemData itemData;
    public int amount = 1;

    public void Initialize(ItemData item, int quantity)
    {
        itemData = item;
        amount = quantity;
    }
}