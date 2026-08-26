using UnityEngine;
using Runtime.Inventory;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private InventoryHolder playerInventory;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void OnValidate()
    {
        if (playerInventory == null) playerInventory = GetComponent<InventoryHolder>();
    }

    public bool HasItem(ItemDataSO item)
    {
        return playerInventory != null && playerInventory.ContainsItem(item);
    }

    public bool AddItem(ItemDataSO item)
    {
        return playerInventory != null && playerInventory.TryAddItem(item);
    }

    public bool RemoveItem(ItemDataSO item)
    {
        return playerInventory != null && playerInventory.TryTakeItem(item);
    }
}