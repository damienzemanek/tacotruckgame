using System;
using System.Collections.Generic;
using EMILtools.Systems;
using UnityEngine;

public class Pickup : Interactible
{
    public PickupSO pickupSO;
    public Rigidbody rb;
    [SerializeReference] public List<PickupTrait> traits = new();

    protected override void Awake()
    {
        base.Awake();
        foreach (var t in traits) 
            t.myPickup = this;
    }

    private void OnEnable()
    {
        if (traits == null || traits.Count == 0) return;
        traits.RemoveAll(t => t == null);
        foreach (var t in traits) t?.ResetTrait();
    }

    public override InteractionEventCtx GetInteractionCtx(Interactor withInteractor) => new()
    {
        _gameObject = gameObject,
        interactionPrompt = pickupSO.pickupPrompt,
        interactor = withInteractor,
    };

    public override bool OnStartInteract(InteractionEventCtx ctx)
    {
        Debug.Log("[PICKUP]: OnInteract Called");
        ctx.interactor.grabber.Grab(rb);
        rb.ResetVel3D();
        return base.OnStartInteract(ctx); // No op
    }
    
}


[Serializable]
public abstract class PickupTrait
{
    public Pickup myPickup;
    public string traitName => GetType().Name;
    public abstract void ResetTrait();
    public virtual void OnStartInteract(Action cb = null) { }
    public virtual void OnHoldInteract(Action cb = null) { }
    public virtual void OnStopInteract(Action cb = null) { }
}


[Serializable]
public class Progressable : PickupTrait
{
    public float cookTimer = 5;
    public float cookTimeMax = 5f;
    public bool reached = false;
    public float perc01 =>  cookTimer / cookTimeMax;

    public override void ResetTrait()
    {
        cookTimer = cookTimeMax;
        reached = false;
    }

    public override void OnHoldInteract(Action cb = null)
    {
        if (reached) return;
        cookTimer -= Time.deltaTime;
        if (cookTimer <= 0)
        {
            reached = true;
            cb?.Invoke();
        }
    }
}

[Serializable]
public class BurnableTrait : PickupTrait
{
    public bool canBurn = false;
    public float burnTimer = 0;
    public float burnMaxTime = 10f;
    public bool burned;
    public override void ResetTrait() => burnTimer = burnMaxTime;

    public override void OnHoldInteract(Action cb = null)
    {
        if (!canBurn || burned) return;
        burnTimer -= Time.deltaTime;
        if (burnTimer <= 0f)
        {
            burned = true;
            cb?.Invoke();
        }
        
    }
}