using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EMILtools.Extensions;
using NUnit.Framework;
using Sirenix.OdinInspector;
using UnityEngine;

public class Ingredient : MonoBehaviour
{
    public Pickup pickup;
    public bool outcomeDetermined;
    public List<PickupTrait> traits = new();

    public void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.TryGetComponent(out Ingredient collidedIngredient))
        {
            return;
        }
        
        Debug.Log($"Ingredient A: {pickup.pickupSO.name} ({pickup.pickupSO.GetEntityId()})");
        Debug.Log($"Ingredient B: {collidedIngredient.pickup.pickupSO.name} ({collidedIngredient.pickup.pickupSO.GetEntityId()})");
        
        if (!PersistentConfigurationDataHolder.Instance.ingredientCombinationDb
                .TryGetCombination(out var comb, pickup.pickupSO, collidedIngredient.pickup.pickupSO)) return;
        
        Debug.Assert(comb != null, "DB should've pulled the comb down");

        
        if(collidedIngredient.outcomeDetermined || outcomeDetermined) return;
        outcomeDetermined = true;
        collidedIngredient.outcomeDetermined = true;
        
        Vector3 midpoint = (transform.position + collidedIngredient.transform.position) / 2f;
        Instantiate(comb.result.Pr_pickup, midpoint, Quaternion.identity);
        Debug.Log("[INGREDIENT] Ingredients combined: " + pickup.pickupSO + " + " + collidedIngredient.pickup.pickupSO + " = " + comb.result.Pr_pickup.name);

        var otherPickup = comb.combinations.FirstOrDefault(c => c.ingredientSO.pickupName == collidedIngredient.pickup.pickupSO.pickupName);
        if (otherPickup != null && otherPickup.consumedWhenCombined) Destroy(collidedIngredient.pickup.gameObject);
        else CoroutineRunner.Instance.StartCoroutine(ResetOutComeDetermineds(collidedIngredient.Get<Ingredient>()));
        
        var myPickup = comb.combinations.FirstOrDefault(c => c.ingredientSO.pickupName == pickup.pickupSO.pickupName);
        if (myPickup != null && myPickup.consumedWhenCombined) Destroy(pickup.gameObject);
        else CoroutineRunner.Instance.StartCoroutine(ResetOutComeDetermineds(pickup.Get<Ingredient>()));
    }

    IEnumerator ResetOutComeDetermineds(Ingredient ing)
    {
        yield return new WaitForSeconds(0.5f);
        ing.outcomeDetermined = false;
    }
}
