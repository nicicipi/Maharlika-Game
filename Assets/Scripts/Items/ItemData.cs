using SaveSystem;
using UnityEngine;

[CreateAssetMenu(fileName = "New Consumable", menuName = "Items/Consumable Data")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;
    public string itemName, itemDescription;
    public Sprite itemsImage;
    public bool isBattleItem;


    [Header("For Shop")]
    public int sellValue;
    public int buyValue;

    [Header("For Consumables")]
    public int amountOfAffect;
    public AffectType affectType;
    public bool isStackable;

    [Header("For Wearables")]
    public BattleStatModifiers modifiers = new();


    public enum ItemType { Consumable, Weapon, Armor }
    public enum AffectType { HP, SP }
}
