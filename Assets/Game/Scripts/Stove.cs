using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using static CookwareIngredientCombinationLoc;


/// <summary>
/// THIS IS PUT ON THE STOVE BUTTON TO START THE STOVE
/// </summary>
public class Stove : Cookware
{
    [ReadOnly] public Ingredient itemOnStove;
    [Required] public CookwareIngredientCombinationLoc stoveEntryLoc;
    
    [SerializeField, Required] protected PickupSO targetProgressionIngredient;
    [ReadOnly] public PickupSO transientOutcome;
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
    
    public void StartStove()
    {
        isCooking = true;
        go_FireEff.gameObject.SetActive(true);
        if (itemOnStove == null) return;
        StopShowingInfoText();
    }

    public void StopStove()
    {
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
        StopShowingInfoText();
        if(itemOnStove)
            ShowInfoText("Ready!");
        TryStoveCookComplete();
    }
    
    public void PutItemOnStove()
    {
        var item = stoveEntryLoc.recipies[cookedMeatOutcomeKey].ingredientProgress[0].ingredientPickup;
        itemOnStove = item.Get<Ingredient>();
        Debug.Log("Put Item On");

        ClearAndReCacheTraitsWithOutcomeForIngredient<Progressable>(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient);
        ClearAndReCacheTraitsWithOutcomeForIngredient<BurnableTrait>(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient);
        
        if (isCooking) StartStove(); // Auto start cooking when detecting target
        else ShowInfoText("Ready!"); // Ready to cook
    }

    public void RemoveItemFromStove()
    {
        StopShowingInfoText();
        TryStoveCookComplete();
        itemOnStove = null;
        Debug.Log("Remove Item From Stove");
    }
    
    
    void FixedUpdate()
    {
        if (!stoveEntryLoc.hasAllIngredients) return;
        if (itemOnStove == null) return;
        if (!isCooking) return;
        
        var cookables = cache_pickupTraits[typeof(Progressable)].OfType<Progressable>();
        foreach (var item in cookables)
            item.OnHoldInteract(() => StartToBurn(item));

        var burnables = cache_pickupTraits[typeof(BurnableTrait)].OfType<BurnableTrait>();
        foreach (var item in burnables)
            item.OnHoldInteract(() => TryBurn(item));
    }

    void StartToBurn(Progressable prog)
    {
        Debug.Log("Started to Burn");
        prog.myPickup.traits.OfType<BurnableTrait>().FirstOrDefault().canBurn = true;
    }

    void TryBurn(BurnableTrait burnable)
    {
        if (!burnable.canBurn) return;
        burnable.myPickup.gameObject.SetActive(false);
        transientOutcome = burntFoodOutcome;
        stoveEntryLoc.ForceRemoveItem(burnable.myPickup);
        ProduceOutcome();
    }

    void TryStoveCookComplete()
    {
        if (!itemOnStove) return;
        
        var progressables = cache_pickupTraits[typeof(Progressable)].OfType<Progressable>();
        foreach (var item in progressables)
        {
            if (!item.reached) continue;
            transientOutcome = cookedMeatOutcomeKey;
            ProduceOutcome();
            stoveEntryLoc.ForceRemoveItem(item.myPickup);
            item.myPickup.gameObject.SetActive(false);
        }
    }
    

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        if (!isCooking) StartStove();
        else StopStove();
        return true;
    }

    public override void ProduceOutcome()
    {
        StopShowingInfoText();
        Instantiate(transientOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        Debug.Log("Stove: Outcome Produced");
    }
}
