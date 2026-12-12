using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using EMILtools.Extensions;
using NUnit.Framework;
using Sirenix.OdinInspector;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class CookwareIngredientCombinationLoc : MonoBehaviour
{
    [Serializable, InlineProperty]
    public class CookwareRecipieProgress
    {
        [SerializeField, ListDrawerSettings(ShowFoldout = false)] public List<IngredientCombinationProgression> ingredientProgress;
        [ReadOnly] [NonSerialized, ShowInInspector] public List<(Collider, int)> enteredIndiceCache = new();
        public Action onHasAllIngredients;
        public Action onNoLongerHasAllIngredients;
    }
    
    [Serializable]
    public class IngredientCombinationProgression
    {
        [Required] public PickupSO ingredient;
        [ReadOnly] public Pickup ingredientPickup;
        [ReadOnly] public bool hasIngredient;
    }

    public bool preventIngredientEntries;
    public bool hasAllIngredients;
    public Cookware cookwareParent;
    [SerializeField] public SerializedDictionary<PickupSO, CookwareRecipieProgress> recipies = new();

    private static Canvas _uiCanvas;
    private static UserInterface _interfaceScript;


    public GameObject Pr_ProgressableSlider;
    
    void Awake()
    {
        _uiCanvas = GameObject.Find("Canvas").GetComponent<Canvas>();
    }

    public CookwareRecipieProgress GetReceipie(PickupSO desiredOutcome) => recipies[desiredOutcome];
    
    void OnTriggerEnter(Collider other)
    {
        if (preventIngredientEntries) return;
        if (!other.TryGetComponent(out Ingredient ingredient)) return;
        bool foundSomething = false;

        foreach (var recipie in recipies)
        {
            var progression = recipie.Value.ingredientProgress.FirstOrDefault(p => p.ingredient == ingredient.pickup.pickupSO);
            if (progression != null) foundSomething = true;
            if (progression == null) continue;
            progression.ingredientPickup = other.gameObject.Get<Pickup>();
            recipie.Value.enteredIndiceCache.Add((other, recipie.Value.ingredientProgress.IndexOf(progression))); 
            progression.hasIngredient = true;
            CheckHasAllIngredients();

            
            void CheckHasAllIngredients()
            {
                if (!recipie.Value.ingredientProgress.All(p => p.hasIngredient)) return;
                Debug.Log("Cookware Ingredient Combination Loc: Has all ingredients");
                hasAllIngredients = true;
                recipie.Value.onHasAllIngredients?.Invoke();
                TryConsumeConsumableIngredients();
            }

            void TryConsumeConsumableIngredients()
            {
                foreach (var i in recipie.Value.ingredientProgress)
                {
                    if (i.ingredient.ConsumableViaCookware.Count == 0) continue;
                    if (!i.ingredient.ConsumableViaCookware.Contains(cookwareParent._cookwareSO)) continue;
                    i.ingredientPickup.gameObject.SetActive(false);
                }
            }
        }
        
        if (!foundSomething)
        {
            _interfaceScript = _uiCanvas.GetComponent<UserInterface>();
            if(_interfaceScript != null)
                _interfaceScript.SpawnNewUIText(36,Color.red,"Incompatible Item");
            else throw new ArgumentException("User Interface script is Null.");
            return;
        }
    }
    
    void ForceConsumeConsumableIngredients()
    {
        foreach (var recipie in recipies)
        {
            foreach (var i in recipie.Value.ingredientProgress)
            {
                if (i.ingredient.ConsumableViaCookware.Count == 0) continue;
                if (!i.ingredient.ConsumableViaCookware.Contains(cookwareParent._cookwareSO)) continue;
                var obj = i.ingredientPickup.gameObject.SetActiveThen(false);
                Destroy(obj);
            }
        }

    }


    public void ForceRemoveItem(Pickup ingredientToRemove)
    {
        foreach (var recipie in recipies)
        {
            foreach (var (collider, index) in recipie.Value.enteredIndiceCache)
            {
                if (collider.gameObject.Get<Pickup>() != ingredientToRemove) continue;
                recipie.Value.enteredIndiceCache.Remove((collider, index));
                break;
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out Ingredient _)) return;
        if (preventIngredientEntries) return;
        foreach (var recipie in recipies)
        {
            foreach (var (collider, index) in recipie.Value.enteredIndiceCache)
            {
                if (collider != other) continue;
                IngredientCombinationProgression progress = recipie.Value.ingredientProgress[index];
                progress.hasIngredient = false;
                progress.ingredientPickup = null;
                recipie.Value.enteredIndiceCache.Remove((collider, index));
                Debug.Log("Exited " + progress.ingredient.Pr_pickup.name);
                break;
            }

            hasAllIngredients = false;
            recipie.Value.onNoLongerHasAllIngredients?.Invoke();
        }
    }
    
    
    

    public void SetPreventIngredientEntries(bool v) => preventIngredientEntries = v;


    public void ResetProgress(PickupSO outcome)
    {
        var recipie = recipies[outcome];
        
        if(recipie == null) Debug.LogError("Recipie not found when resetting progress");
        
        foreach (var t in recipie.ingredientProgress)
        {
            t.ingredientPickup = null;
            t.hasIngredient = false;
        }
        recipie.enteredIndiceCache.Clear();
    }

    public void ResetAllProgress()
    {
        foreach (var r in recipies)
        {
            foreach (var t in r.Value.ingredientProgress)
            {
                t.ingredientPickup = null;
                t.hasIngredient = false;
            }
            r.Value.enteredIndiceCache.Clear();
        }
    }
}


