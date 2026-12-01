using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Recipe", menuName = "Recipe")]
public class RecipeSO : ScriptableObject
{
    [Serializable]
    public class Ingredient
    {
        public Collectible_ItemSO item;
        public int quantity = 1;
    }

    public string recipeName;
    public Sprite icon;
    public List<Ingredient> ingredients = new List<Ingredient>();
    public Collectible_ItemSO[] resultItem;
    [Min(1)] public int resultQuantity = 1;
    public string firstStepScene;

    // true if inventory contains sufficient ingredients
    public bool CanMake(InventoryData inventory)
    {
        if (inventory == null) return false;

        foreach (Ingredient ing in ingredients)
        {
            if (ing.item == null)
            {
                return false;
            }

            if (!inventory.Has(ing.item, ing.quantity)) return false;
        }
        return true;
    }

    public bool TryConsume(InventoryData inventory)
    {
        if (!CanMake(inventory)) return false;

        foreach (Ingredient ing in ingredients)
        {
            inventory.Remove(ing.item, ing.quantity);
        }
        return true;
    }

    public Collectible_ItemSO GetResult(int index = 0)
    {
        if (resultItem == null || resultItem.Length == 0) return null;
        return resultItem[Mathf.Clamp(index, 0, resultItem.Length - 1)];
    }
}