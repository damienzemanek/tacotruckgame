using System;
using System.Collections.Generic;
using System.Linq;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

public sealed class MeatGrinder : Cookware
{
    [Required] public CookwareIngredientCombinationLoc meatEntryLoc;
    [Required] public PickupSO groundMeatOutcome;
    [Required] public PickupSO regularMeatTargetIngredient;
    public bool hasMeatAlready;

    protected override void Awake()
    {
        base.Awake();
        meatEntryLoc.recipies[groundMeatOutcome].onHasAllIngredients += PutMeatInGrinder;
    }

    void Start() => StopShowingInfoText();

    public void PutMeatInGrinder()
    {
        hasMeatAlready = true;
        meatEntryLoc.hasAllIngredients = false;
        meatEntryLoc.SetPreventIngredientEntries(true);
        ShowInfoText("Ready!");
        ClearAndReCacheTraitsWithOutcomeForIngredient<Progressable>(meatEntryLoc, groundMeatOutcome, regularMeatTargetIngredient);
        Debug.Log("Meat Grinder: Put meat in grinder");
    }
    

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        Debug.Log("Meat Grinder: Started using");
        StopShowingInfoText();
        return true;
    }

    public override bool OnHoldInteract(InteractionEventCtx ctx)
    {
        Debug.Log("Meat Grinder: OnHold interact");
        if (cache_pickupTraits[typeof(Progressable)].Count == 0)
        {
            Debug.LogWarning("MeatGrinder: Did not find any meat to modify traits on");
            return false;
        }

        var progressbles = (List<Progressable>)cache_pickupTraits[typeof(Progressable)];
        progressbles.ForEach(t => t.OnHoldInteract(ProduceOutcome));
        return base.OnHoldInteract(ctx);
    }
    
    
    public override bool OnStopInteract(InteractionEventCtx ctx)
    {
        InternlOnStopInteractMeatGrinder();
        
        Debug.Log("Meat Grinder: Stopped using");
        return base.OnStopInteract(ctx);
    }


    void InternlOnStopInteractMeatGrinder()
    {
        if(hasMeatAlready) ShowInfoText("Ready!");
        else StopShowingInfoText();
    }
    

    public override void ProduceOutcome()
    {
        Instantiate(groundMeatOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        meatEntryLoc.SetPreventIngredientEntries(false);
        hasMeatAlready = false;
        meatEntryLoc.hasAllIngredients = false;
        InternlOnStopInteractMeatGrinder();
        Debug.Log("Meat Grinder: Produced meat");

    }


}