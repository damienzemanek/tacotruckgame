using System;
using System.Collections.Generic;
using System.Linq;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

public sealed class MeatGrinder : Cookware
{
    public List<Progressable> cache_meatsToGrind = new();
    [Required] public CookwareIngredientCombinationLoc meatEntryLoc;
    [Required] public PickupSO groundMeatOutcome;
    [Required] public PickupSO regularMeatTargetIngredient;
    public bool hasMeatAlready;
    public bool isMouseHeldAndMeatIsGrinding;
    public bool resetting;

    protected override void Awake()
    {
        base.Awake();
        meatEntryLoc.recipies[groundMeatOutcome].onHasAllIngredients += PutMeatInGrinder;
    }

    private void Start()
    {
        StopShowingInfoText();
    }

    public void PutMeatInGrinder()
    {
        if (resetting) return;
        //ResetProgress();
        hasMeatAlready = true;
        meatEntryLoc.hasAllIngredients = false;
        meatEntryLoc.SetPreventIngredientEntries(true);
        ShowInfoText("Ready!");
        Debug.Log("Meat Grinder: Put meat in grinder");
    }
    
    public void StopResetTime() => resetting = false;

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        // gc & debug
        if (resetting) return false; 
        Debug.Log("Meat Grinder: Started using");
        
        isMouseHeldAndMeatIsGrinding = true;
        StopShowingInfoText();
        
       // CacheTraitsWithOutcomeForIngredient(meatEntryLoc, groundMeatOutcome, regularMeatTargetIngredient, out cache_meatsToGrind);
        return true;
    }

    public override bool OnHoldInteract(InteractionEventCtx ctx)
    {
        Debug.Log("Meat Grinder: OnHold interact");
        if (cache_meatsToGrind.IsEmpty())
        {
            Debug.LogWarning("MeatGrinder: Did not find any meat to modify traits on");
            return false;
        }
        cache_meatsToGrind?.ForEach(t => t.OnHoldInteract(ProduceOutcome));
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
        isMouseHeldAndMeatIsGrinding = false;
        //cookwareProgressSlider.gameObject.SetActive(false);
        if(hasMeatAlready)
            ShowInfoText("Ready!");
        else
            StopShowingInfoText();
    }
    

    public override void ProduceOutcome()
    {
        Instantiate(groundMeatOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        //ResetProgress();
        isMouseHeldAndMeatIsGrinding = false;
        meatEntryLoc.SetPreventIngredientEntries(false);
        hasMeatAlready = false;
        meatEntryLoc.ResetAllProgress();
        meatEntryLoc.hasAllIngredients = false;
        resetting = true;
        InternlOnStopInteractMeatGrinder();
        Invoke(nameof(StopResetTime), 0.5f);
        Debug.Log("Meat Grinder: Produced meat");

    }


}