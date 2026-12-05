using System;
using EMILtools.Systems;
using NUnit.Framework;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using System.Collections.Generic;
using static CookwareIngredientCombinationLoc;


public abstract class Cookware : Interactible
{
    [ReadOnly] public float cookwareProgress => cookwareProgressSlider.value;
    [SerializeField, Required] protected Transform cookwareOutcomeCreationPosition;
    [SerializeField, Required] public CookwareSO _cookwareSO;
    [SerializeField] public TextMeshPro txt_infoText;
    
    public override InteractionEventCtx GetInteractionCtx(Interactor withInteractor) => new()
    {
        _gameObject = gameObject,
        interactionPrompt = _cookwareSO.cookwarePrompt,
        _interactor = withInteractor,
    };
    
    protected override void Awake()
    {
        base.Awake(); 
        ResetProgress();
    }


    public override bool OnInteract(InteractionEventCtx ctx)
    {
        //Debug.Log("[COOKWARE]: OnInteract Called");
        base.OnInteract(ctx);
        return true;
    }
    
    
    public void ProgressCookwareLinear(CookwareRecipieProgress receipieProg)
    {
        receipieProg
        foreach (var p in receipieProg)
        {
            p.cookTimer -= Time.deltaTime;
            ..SetSlider(p.perc01);
            if (!cookwareProgressSlider.IsEmpty) continue;
            ProduceOutcome();
        }
    }

    public bool ProgressCookwareDelayedOutcome(List<Progressable> progressables)
    {
        foreach (var p in progressables)
        {
            p.cookTimer -= Time.deltaTime;
            cookwareProgressSlider.SetSlider(p.perc01);
            if (!cookwareProgressSlider.IsEmpty) return false;
            return true;
        }
    }

    public void ShowInfoText(string txt)
    {
        txt_infoText.gameObject.SetActive(true);
        txt_infoText.text = txt;
    }

    public void StopShowingInfoText() => txt_infoText.gameObject.SetActive(false);
    
    public abstract void ProduceOutcome(); // All cookware will have an outcome associated with their usage
}