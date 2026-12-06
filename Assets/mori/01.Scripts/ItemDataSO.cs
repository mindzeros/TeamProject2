using UnityEngine;

public enum ItemType
{
    Food,
    Drink
}

[CreateAssetMenu(fileName = "ItemDataSO", menuName = "Scriptable Objects/ItemDataSO")]
public class ItemDataSO : ScriptableObject
{
    [Header("Item Data")]
    public int itemID;
    public string itemName;
    [TextArea]
    public string itemDescription;
    public int price;
    public ItemType itemType;

    [Header("Consumable Stats")]
    public float hunger;
    public float thirst;

    [Header("Visual")]
    public Sprite itemIcon;

    public void Use(CharacterStats target)
    {
        if (target == null)
        {
            Debug.Log("회복시킬 대상이 지정되지 않음.");
            return;
        }

        target.RestoreHunger(hunger);
        target.RestoreThirst(thirst);
    }
}
