using System;
using System.Collections.Generic;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using static CookwareIngredientCombinationLoc;


/// <summary>
/// THIS IS PUT ON THE STOVE BUTTON TO START THE STOVE
/// </summary>
public class Stove : Cookware
{
    [Serializable]
    public class CookableAndBurnable
    {
        public Progressable prog;
        public BurnableTrait burn;
    }
    
    public List<(Progressable prog, BurnableTrait burn)> cookableAndBurnable = new();
    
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
    }
    
    public void PutItemOnStove()
    {
        var item = stoveEntryLoc.recipies[cookedMeatOutcomeKey].ingredientProgress[0].ingredientPickup;
        itemOnStove = item.Get<Ingredient>();
        Debug.Log("Put Item On");
        if (isCooking) StartStove(); // Auto start cooking when detecting target
        else ShowInfoText("Ready!"); // Ready to cook
    }

    public void RemoveItemFromStove()
    {
        StopShowingInfoText();
        itemOnStove = null;
        Debug.Log("Remove Item From Stove");
    }
    
    
    void FixedUpdate()
    {
        if (!stoveEntryLoc.hasAllIngredients) return;
        if (itemOnStove == null) return;
        if (!isCooking) return;

        foreach (var item in cookableAndBurnable)
        {
            item.prog.OnHoldInteract(StartToBurn);
        }
        
        foreach (var item in cookableAndBurnable)
            cookable.OnHoldInteract(StartToBurn);

        foreach (var burnable in cache_groundMeatToBurn)
            burnable.OnHoldInteract(() => Burn(burnable));
    }

    void StartToBurn((Progressable prog, BurnableTrait burn) item)
    {
        Debug.Log("Started to Burn");
        CacheTraitsWithOutcomeForIngredient(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient, out cache_groundMeatToBurn);
        item.burn.canBurn = true;
    }

    void Burn(BurnableTrait burnable)
    {
        burnable.myPickup.gameObject.SetActive(false);
        transientOutcome = burntFoodOutcome;
        stoveEntryLoc.ForceRemoveItem(burnable.myPickup);
        ProduceOutcome();
    }

    void TryStoveCookComplete()
    {
        if (!itemOnStove) return;
        ProduceOutcome();
        isCooked = false;
    }
    

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        if (!isCooking)
        {
            CacheTraitsWithOutcomeForIngredient(stoveEntryLoc, cookedMeatOutcomeKey, targetProgressionIngredient, out cookableAndBurnable);
            StartStove();
        }
        else
        {
            StopStove();
        }
        return true;
    }

    public override void ProduceOutcome()
    {
        StopShowingInfoText();
        Instantiate(transientOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        Debug.Log("Stove: Outcome Produced");
    }
}
