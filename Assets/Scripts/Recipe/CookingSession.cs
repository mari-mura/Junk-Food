using UnityEngine;

[CreateAssetMenu(fileName = "CookingSession", menuName = "Cooking Session")]
public class CookingSession : ScriptableObject
{
    [SerializeField] private InventoryData inventoryData;
    public RecipeSO currentRecipe;

    public bool IsActive => currentRecipe != null;

    private void OnEnable()
    {
        hideFlags = HideFlags.DontUnloadUnusedAsset;
    }

    public void Begin(RecipeSO recipe)
    {
        currentRecipe = recipe;
    }

    // adds the finished item to the inventory and ends the recipe
    public bool Complete(int resultIndex = 0)
    {
        if (currentRecipe == null)
        {
            return false;
        }

        if (inventoryData == null)
        {
            return false;
        }

        RecipeSO recipe = currentRecipe;
        currentRecipe = null;

        Collectible_ItemSO result = recipe.GetResult(resultIndex);
        if (result == null)
        {
            Debug.LogWarning($"{recipe.name} has no result item");
            return false;
        }

        // ingredients are already gone, so add it even if the inventory is full
        inventoryData.Add(result, recipe.resultQuantity, ignoreSlotLimit: true);
        return true;
    }
    private void CompleteFromMenu()
    {
        Complete();
    }

    // call when the recipe is cancelled
    public void Clear()
    {
        currentRecipe = null;
    }
}