using System;
using EMILtools.Extensions;
using EMILtools.Systems;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using TMPro;

public class Interactor : MonoBehaviour
{
    [SerializeField] public GameObject _camera;
    [SerializeField] public float _interactDistance = 5f;
    [SerializeField] TextMeshProUGUI _textbox;
    [Required] public Grabber grabber;
    public LayerMask interactionMask;

    public bool holdingDownMouse;
    public Publisher<InteractionEventCtx> OnStartInteraction = new();
    public Publisher<InteractionEventCtx> OnHoldInteraction = new();
    public Publisher<InteractionEventCtx> OnStopInteraction = new();

    
    
    void Update()
    {
        CheckInteraction();
        CheckStopInteraction();
    }

    Interactible cachedInteractible;
    void CheckInteraction()
    {
        // Defence and Setup Mutations
        Debug.DrawRay(_camera.transform.position, _camera.transform.forward, Color.red);
        _textbox.gameObject.SetActive(false);
        
        // raycast hit
        if (!Physics.Raycast(_camera.transform.position, _camera.transform.forward, out RaycastHit hit, _interactDistance, interactionMask))
        {
            cachedInteractible = null;
            return;
        }
        
        // hit an interactable
        if (!hit.collider.gameObject.TryGetComponent(out cachedInteractible) || cachedInteractible == null) return;
        
        // generate interaction ctx
        var ctx = cachedInteractible.GetInteractionCtx(withInteractor: this);
        
        // interaction prompt functionality : All Interactables Have interaction prompts, all interactables get it from different places
        if(!holdingDownMouse) 
        {
            _textbox.gameObject.SetActive(true);
            _textbox.SetText(ctx.interactionPrompt); 
        }
        
        TryInteract(cachedInteractible, ctx);
    }

    public void TryInteract(Interactible interactible, InteractionEventCtx ctx)
    {
        if (Input.GetMouseButton(0) && holdingDownMouse)
        {
            OnHoldInteraction.Publish(ctx);
            Debug.Log("Interactor: Mouse Held");
        }
        
        if (Input.GetMouseButtonDown(0))
        {
            OnStartInteraction.Add(interactible.SubOnInteract);
            OnHoldInteraction.Add(interactible.SubOnHoldInteract);
            OnStopInteraction.Add(interactible.SubOnStopInteract);
            OnStartInteraction.Publish(ctx);
            holdingDownMouse = true;
            Debug.Log("Interactor: Mouse Down");
        }
    }

    void CheckStopInteraction()
    {
        if(!Input.GetMouseButtonUp(0)) return;
        
        grabber.StopGrab();
        holdingDownMouse = false;
        OnStopInteraction.Publish(new() { interactor = this}); // struct so not expensive
    }
        
}