using System;
using System.Collections.Generic;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;


/// <summary>
/// THIS IS PUT ON THE STOVE BUTTON TO START THE STOVE
/// </summary>
public class Stove : Cookware
{
    public List<Progressable> cache_groundMeatToCook = new();
    public List<BurnableTrait> cache_groundMeatToBurn = new();
    
    [ReadOnly] public Ingredient itemOnStove;
    [Required] public CookwareIngredientCombinationLoc stoveEntryLoc;
    
    [SerializeField, Required] protected PickupSO targetProgressionIngredient;
    [ReadOnly] public PickupSO transientOutcome;
    [SerializeField, Required] protected PickupSO cookedMeatOutcomeKey;
    [SerializeField, Required] protected PickupSO burntFoodOutcome;
    [SerializeField] GameObject go_FireEff;
    public bool isCooked = false;
    public bool isCooking = false;
    public bool resetting;

    GameObject cachedToDeleteItemOnStove = null;
    
    void Start()
    {
        StopShowingInfoText();
        stoveEntryLoc.recipies[cookedMeatOutcomeKey].onHasAllIngredients += PutItemOnStove;
        stoveEntryLoc.recipies[cookedMeatOutcomeKey].onNoLongerHasAllIngredients += RemoveItemFromStove;
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
    }



    public void StartStove()
    {
        isCooking = true;
        go_FireEff.gameObject.SetActive(true);
        if (itemOnStove == null || resetting) return;
        StopShowingInfoText();
    }

    public void StopStove()
    {
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
        StopShowingInfoText();
        //cookwareProgressSlider.gameObject.SetActive(false);
        
        if(itemOnStove && !isCooked)
            ShowInfoText("Ready!");
        if (!isCooked || !itemOnStove) return;
        ProduceOutcome();
        isCooked = false;
    }
    
    public void PutItemOnStove()
    {
        if (resetting) return;
        var item = stoveEntryLoc.recipies[cookedMeatOutcomeKey].ingredientProgress[0].ingredientPickup;
        itemOnStove = item.Get<Ingredient>();
        Debug.Log("Put Item On");
        if (isCooking) StartStove(); // Auto start cooking when detecting target
        else ShowInfoText("Ready!"); // Ready to cook

    }

    public void RemoveItemFromStove()
    {
        //cookwareProgressSlider.gameObject.SetActive(false);
        StopShowingInfoText();
        itemOnStove = null;
        Debug.Log("Remove Item From Stove");
    }
    
    public void StopResetTime() => resetting = false;
    
    void FixedUpdate()
    {
        if(!stoveEntryLoc.hasAllIngredients) return;
        if (itemOnStove == null) return;
        if (!isCooking) return;
        if (resetting) return;
        
        foreach (var cookable in cache_groundMeatToCook)
            cookable.OnHoldInteract(StartToBurn);

        foreach (var burnable in cache_groundMeatToBurn)
        {
            Debug.Log("burning");
            burnable.OnHoldInteract();
        }
        
        // if (!isCooked) return;
        // transientOutcome = cookedMeatOutcomeKey;
        // cachedToDeleteItemOnStove = itemOnStove.gameObject;
        // //cookwareProgressSlider.gameObject.SetActive(false);
        // ShowInfoText("Food Burning!");
    }

    void StartToBurn()
    {
        Debug.Log("Started to Burn");
        
        CacheTraitsWithOutcomeForIngredient(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient, out cache_groundMeatToBurn);
    }

    void Burn()
    {
        
    }
    

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        CacheTraitsWithOutcomeForIngredient(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient, out cache_groundMeatToCook);
        StartStove();
        
        return true;
    }

    public override void ProduceOutcome()
    {
        StopShowingInfoText();
        Instantiate(transientOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        //ResetProgress();
        Destroy(cachedToDeleteItemOnStove);
        cachedToDeleteItemOnStove = null;
        itemOnStove = null;
        //burntTraitReference = null;
        stoveEntryLoc.ResetAllProgress();
        stoveEntryLoc.hasAllIngredients = false;
        
        resetting = true;
        Invoke(nameof(StopResetTime), 0.5f);
        Debug.Log("Stove: Outcome Produced");

    }
}
