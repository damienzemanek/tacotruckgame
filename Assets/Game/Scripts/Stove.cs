using System;
using System.Collections;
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
    [Required] public CookwareIngredientCombinationLoc stoveEntryLoc;
    [ReadOnly] public Ingredient itemOnStove;

    [SerializeField, Required] protected PickupSO targetProgressionIngredient;
    [ReadOnly] public PickupSO transientOutcome;
    [SerializeField, Required] protected PickupSO cookedMeatOutcomeKey;
    [SerializeField, Required] protected PickupSO burntFoodOutcome;
    [SerializeField] GameObject go_FireEff;
    public bool isCooking = false;

    public Animator stoveAnimator;
    public string stoveOnAnim = "StoveOn";
    public string stoveOffAnim = "StoveOff";
    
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
        stoveAnimator.Play(stoveOnAnim);
        isCooking = true;
        go_FireEff.gameObject.SetActive(true);
        StopShowingInfoText();
    }

    public void StopStove()
    {
        stoveAnimator.Play(stoveOffAnim);
        isCooking = false;
        go_FireEff.gameObject.SetActive(false);
        StopShowingInfoText();
        TryStoveCookComplete();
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
        Debug.Log("Removing Item from stove");
        if (isCooking)
        {
            TryStoveCookComplete();
        }
        RemoveItemFromCachePickupTraits();
        StopShowingInfoText();
        Debug.Log("Remove Item From Stove");
    }
    
    
    void FixedUpdate()
    {
        if (!stoveEntryLoc.hasAllIngredients) return;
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
        ShowInfoText("Burning...");
        prog.myPickup.traits.OfType<BurnableTrait>().FirstOrDefault().canBurn = true;
    }

    void TryBurn(BurnableTrait burnable)
    {
        if (!burnable.canBurn) return;
        StopShowingInfoText();
        burnable.myPickup.gameObject.SetActive(false);
        transientOutcome = burntFoodOutcome;
        stoveEntryLoc.ForceRemoveItem(burnable.myPickup);
        RemoveItemFromCachePickupTraits();
        ProduceOutcome();
    }
    void RemoveItemFromCachePickupTraits()
    {
        if (cache_pickupTraits.TryGetValue(typeof(Progressable), out var progressableList))
        {
            for (int i = progressableList.Count - 1; i >= 0; i--)
                progressableList.RemoveAt(i);
        }

        if (cache_pickupTraits.TryGetValue(typeof(BurnableTrait), out var burnableList))
        {
            for (int i = burnableList.Count - 1; i >= 0; i--)
                burnableList.RemoveAt(i);
        }
        
        progressableList?.Clear();
        burnableList?.Clear();
        Debug.Log("Removed Traits From Cache");
    }
    
    void TryStoveCookComplete()
    {
        var progressables = cache_pickupTraits[typeof(Progressable)].OfType<Progressable>();

        foreach (var item in progressables)
        {
            if (!item.reached) continue;

            var pickup = item.myPickup;

            transientOutcome = cookedMeatOutcomeKey;
            ProduceOutcome();
            pickup.gameObject.SetActive(false);
            stoveEntryLoc.ForceRemoveItem(pickup);
            Destroy(pickup.gameObject);
            Debug.Log("Stove Cook Complete, destroyed item");
            break;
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
        stoveEntryLoc.SetPreventIngredientEntries(true);
        stoveEntryLoc.ResetAllProgress();
        stoveEntryLoc.hasAllIngredients = false;
        RemoveItemFromCachePickupTraits();
        Instantiate(transientOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        Debug.Log("Stove: Outcome Produced"); 
        StartCoroutine(ReEnable());
    }

    IEnumerator ReEnable()
    {
        Debug.Log("REENABLING");
        yield return new WaitForSeconds(0.5f);
        Debug.Log("REEABLED");
        stoveEntryLoc.SetPreventIngredientEntries(false);
    }

}
