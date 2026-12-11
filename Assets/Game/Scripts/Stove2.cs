using Sirenix.OdinInspector;
using UnityEngine;

public class Stove2 : Cookware
{
    [Required] public CookwareIngredientCombinationLoc stoveEntryLoc;

    [SerializeField, Required] protected PickupSO targetProgressionIngredient;
    [SerializeField, Required] protected PickupSO cookedMeatOutcomeKey;
    [SerializeField, Required] protected PickupSO burntFoodOutcome;
    [SerializeField] GameObject go_FireEff;
    public bool isCooking = false;
    
    void Start()
    {
        StopShowingInfoText();
        stoveEntryLoc.recipies[cookedMeatOutcomeKey].onHasAllIngredients += PutItemOnStove;
        stoveEntryLoc.recipies[cookedMeatOutcomeKey].onNoLongerHasAllIngredients += RemoveItemFromStove;
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
    }
    
    
    public override void ProduceOutcome()
    {
        
    }
    
    public void PutItemOnStove()
    {
        var item = stoveEntryLoc.recipies[cookedMeatOutcomeKey].ingredientProgress[0].ingredientPickup;
        Debug.Log("Put Item On");

        ClearAndReCacheTraitsWithOutcomeForIngredient<Progressable>(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient);
        ClearAndReCacheTraitsWithOutcomeForIngredient<BurnableTrait>(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient);
        
        if (isCooking) StartStove(); // Auto start cooking when detecting target
        else ShowInfoText("Ready!"); // Ready to cook
    }

    public void RemoveItemFromStove()
    {
        if (!isCooking) return;
        StopShowingInfoText();
        Debug.Log("Remove Item From Stove");
    }

    
        
    public void StartStove()
    {
        isCooking = true;
        go_FireEff.gameObject.SetActive(true);
    }

    public void StopStove()
    {
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
        StopShowingInfoText();
    }

}
