using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

public class Combiner : Cookware
{
    public CookwareIngredientCombinationLoc loc;
    public IngredientCombinationDb combinerDb => PersistentConfigurationDataHolder.Instance.combinerCombinationsDb;
    public PickupSO transientOutcome = null;

    [Required] public Animator leverAnimator;
    [Required] public string leverAnimPull = "Pull";


    void Start()
    {
        foreach (var recipie in loc.recipies)
        {
            recipie.Value.onHasAllIngredients += ReadyToCombine;
            recipie.Value.onNoLongerHasAllIngredients += NotReadyToCombine;
        }
    }

    public void ReadyToCombine()
    {
        ShowInfoText("Pull Lever to Combine");
    }

    public void NotReadyToCombine()
    {
        StopShowingInfoText();
    }

    public override void ProduceOutcome()
    {
        StopShowingInfoText();
        loc.SetPreventIngredientEntries(true);
        loc.ResetAllProgress();
        loc.hasAllIngredients = false;
        Instantiate(transientOutcome.Pr_pickup, cookwareOutcomeCreationPosition.position, Quaternion.identity);
        Debug.Log("Combiner: Outcome Produced"); 
        StartCoroutine(ReEnable());
        transientOutcome = null;
    }

    IEnumerator ReEnable()
    {
        Debug.Log("Combiner REENABLING");
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Combiner REEABLED");
        loc.SetPreventIngredientEntries(false);
    }

    public void TryCleanup()
    {
        // Clean up destroyed or null ingredient references
        foreach (var recipie in loc.recipies.Values)
        {
            recipie.ingredientProgress.RemoveAll(ip =>
                ip == null ||
                ip.ingredient == null ||
                ip.ingredientPickup == null ||
                ip.ingredientPickup.gameObject == null);
        }
    }

    public void Combine()
    {
        
        if (!loc.hasAllIngredients) return;
        
        Debug.Log("Combiner: Combining");

        var ingredients = loc.recipies;
        List<CookwareIngredientCombinationLoc.CookwareRecipieProgress> allRecepiesItTakes = ingredients.Values.ToList();

        leverAnimator.Play(leverAnimPull);
        
        
        foreach (var recipie in allRecepiesItTakes)
        {
            Debug.Log("Combiner: searching on recipie: " + recipie.ingredientProgress.Count + " ingredients" + recipie.ingredientProgress.Select(ip => ip.ingredient.name).Aggregate((a, b) => a + ", " + b));
            if (recipie.ingredientProgress.Any(i => i.ingredientPickup == null)) continue;
            
            var allIngredients = recipie.ingredientProgress
                .Select(ip => ip.ingredient)
                .ToList();
            
            var allIngredientProgss = recipie.ingredientProgress
                .Select(ip => ip.ingredientPickup)
                .ToList();
            

            if (!combinerDb.TryGetCombination(out var result, allIngredients.ToArray()))
            {
                Debug.Log("No Combination Found");
                UserInterface.Instance.SpawnNewUIText(30,Color.red,"Testing");
                continue;
            }

            if (allIngredientProgss.All(p => p != null))
            {
                for (int i = allIngredientProgss.Count - 1; i >= 0; i--)
                {
                    var obj = allIngredientProgss[i].gameObject.SetActiveThen(false);
                    Destroy(obj);
                }
            }
            
            transientOutcome = result.result;
            Debug.Log("Combiner: Combination Found " + transientOutcome.name);
            break;
        }

        if (transientOutcome == null)
        {
            Debug.Log("No Combination Found [Ended Search] ");
            return;
        }
        ProduceOutcome();
    }
    
}
