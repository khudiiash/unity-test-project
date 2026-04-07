using UnityEngine;
using System.Collections.Generic;
using System;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [SerializeField] private int maxSlots = 20;
    [SerializeField] private Transform itemContainer;

    private Dictionary<string, InventorySlot> _inventory = new();

    public event Action<string, int> OnItemAdded;
    public event Action<string> OnItemRemoved;

    private void Awake()
    {
        Instance = this;
    }

    public bool AddItem(string itemId, int quantity = 1)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            Debug.LogWarning("Cannot add item with empty ID");
            return false;
        }

        if (_inventory.ContainsKey(itemId))
        {
            _inventory[itemId].quantity += quantity;
        }
        else
        {
            _inventory.Add(itemId, new InventorySlot(itemId, quantity));
        }

        OnItemAdded?.Invoke(itemId, quantity);
        return true;
    }

    public bool RemoveItem(string itemId, int quantity = 1)
    {
        if (!_inventory.ContainsKey(itemId))
            return false;

        _inventory[itemId].quantity -= quantity;

        if (_inventory[itemId].quantity == 0)
        {
            _inventory.Remove(itemId);
            OnItemRemoved?.Invoke(itemId);
        }

        return true;
    }

    public InventorySlot GetItem(string itemId)
    {
        return _inventory.ContainsKey(itemId) ? _inventory[itemId] : null;
    }

    public void RefreshUI()
    {
        foreach (Transform child in itemContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (var kvp in _inventory)
        {
            GameObject slot = Instantiate(
                Resources.Load<GameObject>("UI/InventorySlot"),
                itemContainer
            );
            slot.GetComponent<InventorySlotUI>().Setup(kvp.Value);
        }
    }

    public void SaveInventory()
    {
        string json = JsonUtility.ToJson(_inventory);
        PlayerPrefs.SetString("inventory", json);
        PlayerPrefs.Save();
    }

    public void LoadInventory()
    {
        if (PlayerPrefs.HasKey("inventory"))
        {
            string json = PlayerPrefs.GetString("inventory");
            _inventory = JsonUtility.FromJson<Dictionary<string, InventorySlot>>(json);
        }
    }
}

[System.Serializable]
public class InventorySlot
{
    public string itemId;
    public int quantity;

    public InventorySlot(string id, int qty)
    {
        itemId = id;
        quantity = qty;
    }
}

