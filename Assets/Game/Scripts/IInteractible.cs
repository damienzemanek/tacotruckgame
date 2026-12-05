using System;
using EMILtools.Systems;
using UnityEngine;

[Serializable]
public struct InteractionEventCtx
{
    public GameObject _gameObject;
    public Interactor interactor;
    public string interactionPrompt;
}

public abstract class Interactible : MonoBehaviour
{
    public abstract InteractionEventCtx GetInteractionCtx(Interactor withInteractor);
    
    public Sub<InteractionEventCtx> SubOnInteract;
    public Sub<InteractionEventCtx> SubOnHoldInteract;
    public Sub<InteractionEventCtx> SubOnStopInteract;

    protected virtual void Awake()
    {
        SubOnInteract = new(OnStartInteract);
        SubOnStopInteract = new(OnStopInteract);
        SubOnHoldInteract = new(OnHoldInteract);
    }

    public virtual bool OnStartInteract(InteractionEventCtx ctx) => true;
    public virtual bool OnHoldInteract(InteractionEventCtx ctx) => true;
    public virtual bool OnStopInteract(InteractionEventCtx ctx)
    {
        ctx.interactor.OnStartInteraction.Remove(SubOnInteract);
        ctx.interactor.OnStopInteraction.Remove(SubOnStopInteract);
        ctx.interactor.OnHoldInteraction.Remove(SubOnHoldInteract);
        return true;
    }
}

