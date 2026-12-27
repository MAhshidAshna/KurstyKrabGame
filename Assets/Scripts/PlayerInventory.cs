
using UnityEngine;
using System.Collections.Generic;

public enum IngredientState
{
    Unprepared,
    Prepared,
    Cooking,
    Cooked
}

[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public IngredientState state;
    public int quantity;
    public bool canBePrepared;

    public InventoryItem(string name, int amount, bool canPrepare)
    {
        itemName = name;
        quantity = amount;
        state = IngredientState.Unprepared;
        canBePrepared = canPrepare;
    }
}

public class PlayerInventory : MonoBehaviour
{
    [Header("Food Inventory")]
    public List<InventoryItem> items = new List<InventoryItem>();

    // برای سازگاری با اسکریپت‌های قبلی
    public string currentItem = "";

    public void AddItem(
        string itemName,
        int amount = 1,
        bool canBePrepared = true
    )
    {
        InventoryItem existingItem = items.Find(
            item => item.itemName == itemName &&
                    item.state == IngredientState.Unprepared
        );

        if (existingItem != null)
        {
            existingItem.quantity += amount;
        }
        else
        {
            items.Add(new InventoryItem(
                itemName,
                amount,
                canBePrepared
            ));
        }

        Debug.Log(itemName + " added to inventory.");
    }

    public void PrepareAllIngredients()
    {
        int preparedCount = 0;

        foreach (InventoryItem item in items)
        {
            if (item.canBePrepared &&
                item.state == IngredientState.Unprepared)
            {
                item.state = IngredientState.Prepared;
                preparedCount += item.quantity;
            }
        }

        if (preparedCount > 0)
        {
            Debug.Log("All ingredients have been prepared!");
        }
        else
        {
            Debug.Log("There are no ingredients to prepare.");
        }
    }

    public bool HasItem(string itemName, IngredientState state)
    {
        return items.Exists(
            item => item.itemName == itemName &&
                    item.state == state &&
                    item.quantity > 0
        );
    }

    public void RemoveItem(string itemName, IngredientState state)
    {
        InventoryItem item = items.Find(
            x => x.itemName == itemName &&
                 x.state == state &&
                 x.quantity > 0
        );

        if (item == null)
            return;

        item.quantity--;

        if (item.quantity <= 0)
            items.Remove(item);
    }

    // توابع قدیمی برای جلوگیری از خطای اسکریپت‌های فعلی
    public void SetItem(string item)
    {
        currentItem = item;
        Debug.Log("Item: " + currentItem);
    }

    public void ClearItem()
    {
        currentItem = "";
        Debug.Log("Hands are empty.");
    }

    public bool IsEmpty()
    {
        return currentItem == "";
    }
}


