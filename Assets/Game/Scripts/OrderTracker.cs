using System;
using System.Collections.Generic;
using DesignPatterns.CreationalPatterns;
using DG.Tweening;
using EMILtools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.SceneManagement;
public class OrderTracker : Singleton<OrderTracker>
{
    
    [Serializable]
    public class Order
    {
        public Action OnFinishOrder;
        public string name;
        public bool complete;
    }

    public float walkUpDuration = 4f;
    [FormerlySerializedAs("placementZone")] [Required] public IngredientPlacementZone loc;
    [Required] public CustomersConfig customersConfig;
    [Required] public GameObject customerPrefab;
    [Required] public Transform custSpawnLoc;
    [Required] public Transform windowWalkUpLoc;
    [ReadOnly] public int currentCustomer = 0;
    [ReadOnly] public List<Order> orders = new();

    protected override void Awake()
    {
        base.Awake();
        loc.onHasAllIngredients += () => FinishOrder(customersConfig.customers[currentCustomer].customerName);
    }

    [Button]
    public void ImmeideteWin()
    {
        currentCustomer = customersConfig.customers.Length;
        SpawnCustomer();
    }
    
    void Start()
    {
        currentCustomer = -1;
    }

    public void FinishOrder(string orderName)
    {
        Debug.Log("Finishing Order: " + orderName);
        // for logan: make foreach loop that calls .Invoke() on the order
        // then mark the order as complete

        // for damien: Thank you for providing more context, I think I did what you asked within the code, but I might have followed it to stringently. Please message me if you need changed to be made.
        
        foreach(Order order in orders)
        {
            Debug.Log("Checking Order: " + order.name);
            if(order.name == orderName)
            {
                Debug.Log("Match Found, Finishing");
                order.OnFinishOrder?.Invoke();
                order.complete = true;
                Debug.Log("Finished Order: " + orderName + "");
            }
        }
        SpawnCustomer();
        // end
    }

    public void RingBell() => SpawnCustomer();

    [Button]
    public void SpawnCustomer()
    {
        currentCustomer++;
        if (customersConfig.customers.Length <= currentCustomer)
        {
            TimeTracker.Instance.Won();
            Invoke(nameof(Win), 3f);
            return;
        }
        Sequence seq = DOTween.Sequence();
        var newCustomer = Instantiate(customerPrefab, custSpawnLoc);
        newCustomer.transform.SetParent(null);
        newCustomer.transform.position = Vector3.zero;
        var customer = newCustomer.Get<Customer>();
        customer.config = customersConfig;
        customer.myIndex = currentCustomer;
        SubscribeCustomer(customersConfig.customers[currentCustomer].customerName);
        seq.Append(newCustomer.transform.DOLocalMove(windowWalkUpLoc.transform.position, walkUpDuration));
        seq.OnComplete(() =>
        {
            customer.DisplayOrder();
            List<PickupSO> ingredients = new List<PickupSO>();
            ingredients.Add(customer.config.customers[currentCustomer].order);
            loc.FillIngredientProgression(ingredients);
        });
        seq.Play();
    }


    public void SubscribeCustomer(string customerName)
    {
        Order newOrder = new()
        {
            name = customerName,
            OnFinishOrder = null,
            complete = false
        };
        orders.Add(newOrder);
    }


    void Win()
    {
        SceneManager.LoadScene("Title");
    }
}