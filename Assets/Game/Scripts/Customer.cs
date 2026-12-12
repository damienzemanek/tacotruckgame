using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class Customer : MonoBehaviour
{
    OrderTracker orders => OrderTracker.Instance;
    
    public int myIndex;
    [ReadOnly] public CustomersConfig config;
    public Vector3 walkAwayPositionOffset;
    public float walkAwayDuration;

    [Required] public TextMeshPro text_name;

    void OnEnable()
    {
        text_name.text = "";
    }

    public void DisplayOrder()
    {
        text_name.text = "Wants: " + config.customers[myIndex].order.pickupName;
        text_name.gameObject.SetActive(true);
        orders.orders[myIndex].OnFinishOrder += GivenFood;
    }
    
    public void GivenFood()
    {
        text_name.gameObject.SetActive(false);
        transform.DOLocalMove(transform.position + walkAwayPositionOffset, walkAwayDuration);
    }
    
    
}