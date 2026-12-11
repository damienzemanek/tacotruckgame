using System;
using System.Collections;
using EMILtools.Systems;
using NUnit.Framework;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using EMILtools.Extensions;
using static CookwareIngredientCombinationLoc;

using System;

namespace AYellowpaper.SerializedCollections
{
}

public abstract class Cookware : Interactible
{
    [DrawWithUnity, NonSerialized] public SerializedDictionary<Type, IList> cache_pickupTraits = new();
    [SerializeField, Required] protected Transform cookwareOutcomeCreationPosition;
    [SerializeField, Required] public CookwareSO _cookwareSO;
    [SerializeField] public TextMeshPro txt_infoText;
    
    public override InteractionEventCtx GetInteractionCtx(Interactor withInteractor) => new()
    {
        _gameObject = gameObject,
        interactionPrompt = _cookwareSO.cookwarePrompt,
        interactor = withInteractor,
    };
    
    public void ClearAndReCacheTraitsWithOutcomeForIngredient<TTrait>(
        CookwareIngredientCombinationLoc entryLoc,
        PickupSO outcomeKey,
        PickupSO searchForIngredient)
    where TTrait : PickupTrait
    {
        // cache the traits of the meat
        var progression = entryLoc.recipies[outcomeKey].ingredientProgress
            .FirstOrDefault(i => i.ingredient == searchForIngredient);
        
        if (progression == null) 
            { Debug.LogWarning("No Progression Found when searching for ingredient: " + searchForIngredient.pickupName); return; }
        
        var typedList = (List<TTrait>)cache_pickupTraits.GetOrAdd(typeof(TTrait), () => new List<TTrait>());
        typedList.Clear();
        typedList.AddRange(progression.ingredientPickup.traits.OfType<TTrait>());
        
        if (cache_pickupTraits[typeof(TTrait)].Count == 0)
            { Debug.LogError($"Recache: Did not find any Traits ({nameof(TTrait)} for outcomeKey {outcomeKey.pickupName})"); return; }
    }
    
    // public void ProgressCookwareLinear(CookwareRecipieProgress receipieProg)
    // {
    //
    //     foreach (var p in receipieProg)
    //     {
    //         p.cookTimer -= Time.deltaTime;
    //         ..SetSlider(p.perc01);
    //         if (!cookwareProgressSlider.IsEmpty) continue;
    //         ProduceOutcome();
    //     }
    // }
    //
    // public bool ProgressCookwareDelayedOutcome(List<Progressable> progressables)
    // {
    //     foreach (var p in progressables)
    //     {
    //         p.cookTimer -= Time.deltaTime;
    //         cookwareProgressSlider.SetSlider(p.perc01);
    //         if (!cookwareProgressSlider.IsEmpty) return false;
    //         return true;
    //     }
    // }

    public void ShowInfoText(string txt)
    {
        txt_infoText.gameObject.SetActive(true);
        txt_infoText.text = txt;
    }

    public void StopShowingInfoText() => txt_infoText.gameObject.SetActive(false);
    
    public abstract void ProduceOutcome(); // All cookware will have an outcome associated with their usage
}