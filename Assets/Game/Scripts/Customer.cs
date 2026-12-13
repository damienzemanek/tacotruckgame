using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Serialization;

public class Customer : MonoBehaviour
{
    OrderTracker orders => OrderTracker.Instance;
    
    public int myIndex;
    [ReadOnly] public CustomersConfig config;
    public Vector3 walkAwayPositionOffset;
    public float walkAwayDuration;

    public AudioSource _monsterVoice;
    [SerializeField]public AudioClip _monsterOrder;
    [SerializeField]public AudioClip _monsterAngry;
    [SerializeField]public AudioClip _monsterPleased;

    [SerializeField] public RuntimeAnimatorController _ctrlAnim;
    public Animator _anim;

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
        _anim.SetBool("HasReachedTruck", true);
        _monsterVoice.PlayOneShot(_monsterOrder);
    }
    
    public void GivenFood()
    {
        txt_orderNamelabel.gameObject.SetActive(false);
        transform.DOLocalMove(transform.position + walkAwayPositionOffset, walkAwayDuration);
        transform.Rotate(0f, -90f, 0f, Space.World);
        _anim.SetBool("OrderFulfilled", true);
        _anim.SetBool("HasReachedTruck", false);
        _monsterVoice.PlayOneShot(_monsterPleased);
    }
    
    
}