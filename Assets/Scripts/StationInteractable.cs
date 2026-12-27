
using UnityEngine;
using System.Collections;

public class StationInteractable : MonoBehaviour
{
    public enum StationType
    {
        Fridge,
        PrepCounter,
        Stove
    }

    [Header("Station Settings")]
    public StationType stationType;

    [Header("Cooking Settings")]
    public float cookingDuration = 5f;

    private bool isCooking = false;

    public void Interact(PlayerInventory inventory)
    {
        switch (stationType)
        {
            case StationType.Fridge:
                UseFridge(inventory);
                break;

            case StationType.PrepCounter:
                UsePrepCounter(inventory);
                break;

            case StationType.Stove:
                UseStove(inventory);
                break;
        }
    }

    void UseFridge(PlayerInventory inventory)
    {
        if (inventory.IsEmpty())
        {
            inventory.SetItem("Raw Ingredients");

            Debug.Log("Raw ingredients collected from the fridge.");
        }
        else
        {
            Debug.Log("Your hands are full!");
        }
    }

    void UsePrepCounter(PlayerInventory inventory)
    {
        if (inventory.currentItem == "Raw Ingredients")
        {
            inventory.SetItem("Prepared Ingredients");

            Debug.Log("Ingredients are prepared!");
        }
        else
        {
            Debug.Log("You need raw ingredients first.");
        }
    }

    void UseStove(PlayerInventory inventory)
    {
        if (isCooking)
        {
            Debug.Log("The food is still cooking!");
            return;
        }

        if (inventory.currentItem == "Prepared Ingredients")
        {
            StartCoroutine(CookFood(inventory));
        }
        else
        {
            Debug.Log("You need to prepare the ingredients first.");
        }
    }

    IEnumerator CookFood(PlayerInventory inventory)
    {
        isCooking = true;

        inventory.SetItem("Cooking");

        Debug.Log("Cooking has started...");

        yield return new WaitForSeconds(cookingDuration);

        inventory.SetItem("Ready Food");

        Debug.Log("The food is ready!");

        isCooking = false;
    }
}
