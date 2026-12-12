using System;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
[CreateAssetMenu(menuName = "SO/Customers", fileName = "Customers")]
public class CustomersConfig : ScriptableObject
{
    [Serializable]
    public class CustomerData
    {
        public string customerName;
        [Required] public PickupSO order;
    }
    
    public CustomerData[] customers;
    public string GetName(int index) => customers[index].customerName;
}