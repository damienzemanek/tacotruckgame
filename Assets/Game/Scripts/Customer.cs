using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class Customer : MonoBehaviour
{
    OrderTracker orders => OrderTracker.Instance;
    
    public int myIndex;
    [ReadOnly] public CustomersConfig config;
    public Vector3 walkAwayPositionOffset;
    public float walkAwayDuration;

    public SpriteRenderer sprRend_Order;
    
    public void DisplayOrder()
    {
        sprRend_Order.sprite = config.customers[myIndex].order.art;
        sprRend_Order.gameObject.SetActive(true);
    }
    
    public void GivenFood()
    {
        sprRend_Order.gameObject.SetActive(false);
        transform.DOLocalMove(transform.position + walkAwayPositionOffset, walkAwayDuration);
    }
    
    
}