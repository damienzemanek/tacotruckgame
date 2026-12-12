using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class Customer : MonoBehaviour
{
    OrderTracker orders => OrderTracker.Instance;
    
    public int myIndex;
    [ReadOnly] public CustomersConfig config;
    public Vector3 walkAwayPositionOffset;
    public float walkAwayDuration;

    [FormerlySerializedAs("text_name")] [Required] public TextMeshPro txt_orderNamelabel;
    [Required] public TextMeshPro txt_customerNameLabel;


    void OnEnable()
    {
        txt_orderNamelabel.text = "";
        txt_customerNameLabel.text = "";
    }

    public void DisplayOrder()
    {
        txt_customerNameLabel.text = config.customers[myIndex].customerName;
        txt_orderNamelabel.text = "Wants: " + config.customers[myIndex].order.pickupName;
        txt_orderNamelabel.gameObject.SetActive(true);
        orders.orders[myIndex].OnFinishOrder += GivenFood;
    }
    
    public void GivenFood()
    {
        txt_orderNamelabel.gameObject.SetActive(false);
        transform.DOLocalMove(transform.position + walkAwayPositionOffset, walkAwayDuration);
    }
    
    
}