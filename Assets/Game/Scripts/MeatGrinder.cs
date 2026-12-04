using System;
using EMILtools.Extensions;
using UnityEngine;

public sealed class MeatGrinder : Cookware
{
    public CookwareIngredientCombinationLoc meatEntryLoc;
    public PickupSO groundMeatOutcome;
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
        ResetProgress();
        hasMeatAlready = true;
        meatEntryLoc.hasAllIngredients = false;
        meatEntryLoc.SetPreventIngredientEntries(true);
        ShowInfoText("Ready!");
        Debug.Log("Meat Grinder: Put meat in grinder");
    }
    
    public void StopResetTime() => resetting = false;
    

    // Meat Grinder: GRINDS THE MEAT
    // CALLED IN FIXED TIME POLL
    void FixedUpdate()
    {
        if (!hasMeatAlready) return;
        if (!isMouseHeldAndMeatIsGrinding) return;
        if (resetting) return;
        ProgressCookwareLinear();
        Debug.Log("Meat Grinder: Meat Remaining: " + cookwareProgress);
    }

    public override bool OnInteract(InteractionEventCtx ctx)
    {
        if (resetting) return false;
        Debug.Log("Meat Grinder: Started using");
        base.OnInteract(ctx);
        isMouseHeldAndMeatIsGrinding = true;
        cookwareProgressSlider.gameObject.SetActive(hasMeatAlready);
        StopShowingInfoText();
        return true;
    }

    public override bool OnStopInteract(InteractionEventCtx ctx)
    {
        InternlOnStopInteractMeatGrinder();
        return base.OnStopInteract(ctx);
    }

    void InternlOnStopInteractMeatGrinder()
    {
        Debug.Log("Meat Grinder: Stopped using");
        isMouseHeldAndMeatIsGrinding = false;
        cookwareProgressSlider.gameObject.SetActive(false);
        if(hasMeatAlready)
            ShowInfoText("Ready!");
        else
            StopShowingInfoText();
    }
    

    public override void ProduceOutcome()
    {
        Instantiate(groundMeatOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        ResetProgress();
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