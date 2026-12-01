using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "InventoryData", menuName = "Inventory Data")]
public class InventoryData : ScriptableObject
{
    [Serializable]
    public class Entry
    {
        public Collectible_ItemSO item;
        public int quantity;
    }

    [SerializeField] private int maxSlots = 12;
    [SerializeField] private List<Entry> entries = new List<Entry>();

    [Header("Burden")]
    // every object weighs the same for now but we can change this
    [SerializeField] private float burdenPerObject = 10f;
    // burden bar value is set to 100 but we can also change this depending on how much we want to limit inventory
    [SerializeField] private float maxBurden = 100f;

    public IReadOnlyList<Entry> Entries => entries;
    public float MaxBurden => maxBurden;

    // The UI subscribes so it only redraws when something changes.
    public event Action Changed;

    private void OnEnable()
    {
        hideFlags = HideFlags.DontUnloadUnusedAsset;
    }
    
    // ignoreSlotLimit lets an earned item in even when full, like a finished dish
    public bool Add(Collectible_ItemSO item, int quantity = 1, bool ignoreSlotLimit = false)
    {
        if (item == null || quantity <= 0) return false;

        // stack onto an existing entry of the same item
        Entry existing = entries.Find(e => e.item == item);
        if (existing != null)
        {
            existing.quantity += quantity;
            Changed?.Invoke();
            return true;
        }
        
        // full inventory
        if (entries.Count >= maxSlots && !ignoreSlotLimit) return false;

        entries.Add(new Entry { item = item, quantity = quantity });
        Changed?.Invoke();
        return true;
    }

    public bool Remove(Collectible_ItemSO item, int quantity = 1)
    {
        Entry existing = entries.Find(e => e.item == item);
        if (existing == null || existing.quantity < quantity) return false;

        existing.quantity -= quantity;
        if (existing.quantity <= 0) entries.Remove(existing);
        Changed?.Invoke();
        return true;
    }

    public int GetQuantity(Collectible_ItemSO item)
    {
        Entry e = entries.Find(x => x.item == item);
        return e != null ? e.quantity : 0;
    }

    public bool Has(Collectible_ItemSO item, int quantity = 1) => GetQuantity(item) >= quantity;

    // total weight of objects carried
    public float GetBurden()
    {
        int objects = 0;
        foreach (Entry e in entries) objects += e.quantity;
        return objects * burdenPerObject;
    }

    // 0 when empty 1 at full burden
    public float GetBurden01()
    {
        return maxBurden <= 0f ? 0f : Mathf.Clamp01(GetBurden() / maxBurden);
    }

    // swaps dirty item to clean item
    public bool TryConvert(Collectible_ItemSO from, Collectible_ItemSO to)
    {
        if (from == null || to == null || from == to) return false;

        Entry source = entries.Find(e => e.item == from);
        if (source == null || source.quantity < 1) return false;

        Entry target = entries.Find(e => e.item == to);
        bool sourceDisappears = source.quantity == 1;
        
        if (target == null && !sourceDisappears && entries.Count >= maxSlots) return false;

        source.quantity--;
        if (source.quantity <= 0) entries.Remove(source);

        if (target != null) target.quantity++;
        else entries.Add(new Entry { item = to, quantity = 1 });

        Changed?.Invoke();
        return true;
    }

    // call when new game is started
    public void Clear()
    {
        entries.Clear();
        Changed?.Invoke();
    }
}