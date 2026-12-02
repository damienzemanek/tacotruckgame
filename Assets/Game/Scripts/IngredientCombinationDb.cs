using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "IngredientCombinationDb", menuName = "SO/Ingredient Combination Db")]
public class IngredientCombinationDb : ScriptableObject
{

    [Serializable]
    public class IngredientMutationConfig
    {
        public PickupSO ingredientSO;
        public bool consumedWhenCombined;
    }
    
    [Serializable]
    public class IngredientCombinationResult
    {
        public int size => combinations.Count;
        public List<IngredientMutationConfig> combinations;
        public PickupSO result;
    }

    [SerializeReference] public List<IngredientCombinationResult> db;

    public bool TryGetCombination(out IngredientCombinationResult comb, params PickupSO[] ingredients)
    {
        comb = null;

        foreach (var combination in db)
        {
            if (ingredients.Length != combination.size)
                continue;

            var remaining = new List<PickupSO>(
                combination.combinations.Select(c => c.ingredientSO));

            foreach (var ing in ingredients)
            {
                int index = remaining.IndexOf(ing);
                if (index < 0) break;

                remaining.RemoveAt(index);
            }

            if (remaining.Count != 0)
                continue;

            comb = combination;
            return true;
        }

        return false;
    }
    
    public bool TryGetResult(out PickupSO result, params PickupSO[] ingredients)
    {
        result = null;

        foreach (var combination in db)
        {
            if (ingredients.Length != combination.size)
                continue;

            var required = new HashSet<PickupSO>(
                combination.combinations.Select(c => c.ingredientSO));

            if (required.Count != combination.size)
                continue;

            if (!ingredients.All(required.Contains))
                continue;

            result = combination.result;
            return true;
        }

        return false;
    }
}