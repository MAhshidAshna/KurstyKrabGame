
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class FridgeUI : MonoBehaviour
{
    public GameObject fridgePanel;

    public Button lettuceButton;
    public Button tomatoButton;
    public Button cheeseButton;
    public Button beefButton;
    public Button potatoButton;

    public Button confirmButton;
    public Button closeButton;

    public PlayerInventory inventory;
    public PlayerController playerController;

    private HashSet<string> selectedItems = new HashSet<string>();

    private Color normalColor = Color.white;
    private Color selectedColor = new Color(0.5f, 1f, 0.5f);

    void Start()
    {
        fridgePanel.SetActive(false);

        lettuceButton.onClick.AddListener(() => ToggleItem("Lettuce", lettuceButton));
        tomatoButton.onClick.AddListener(() => ToggleItem("Tomato", tomatoButton));
        cheeseButton.onClick.AddListener(() => ToggleItem("Cheese", cheeseButton));
        beefButton.onClick.AddListener(() => ToggleItem("Beef", beefButton));
        potatoButton.onClick.AddListener(() => ToggleItem("Potato", potatoButton));

        confirmButton.onClick.AddListener(ConfirmSelection);
        closeButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        selectedItems.Clear();
        ResetButtonColors();

        fridgePanel.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;
    }

    void ToggleItem(string itemName, Button button)
    {
        if (selectedItems.Contains(itemName))
        {
            selectedItems.Remove(itemName);
            button.image.color = normalColor;
        }
        else
        {
            selectedItems.Add(itemName);
            button.image.color = selectedColor;
        }
    }

    void ConfirmSelection()
    {
        foreach (string item in selectedItems)
        {
            bool canBePrepared = item != "Beef";

            inventory.AddItem(item, 1, canBePrepared);
        }

        Debug.Log("Selected ingredients added to inventory.");

        Close();
    }

    public void Close()
    {
        fridgePanel.SetActive(false);
        selectedItems.Clear();
        ResetButtonColors();

        if (playerController != null)
            playerController.enabled = true;
    }

    void ResetButtonColors()
    {
        lettuceButton.image.color = normalColor;
        tomatoButton.image.color = normalColor;
        cheeseButton.image.color = normalColor;
        beefButton.image.color = normalColor;
        potatoButton.image.color = normalColor;
    }
}

