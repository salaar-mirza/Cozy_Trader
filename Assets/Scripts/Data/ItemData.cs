using UnityEngine;



[CreateAssetMenu(fileName = "NewItem", menuName = "RPG/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemID;
    public string itemName;
    public Sprite icon;
    public ItemTypes itemType;
    public ItemRarity itemRarity;

    [Header("Pricing")]
    public int buyingPrice;
    public int sellingPrice;

    [Header("Stacking & Quantity")]
    public bool isPlayerStackable;
    public int maxStack = 20;
    public float weight; 

    [TextArea(2, 5)]
    public string description;
}
