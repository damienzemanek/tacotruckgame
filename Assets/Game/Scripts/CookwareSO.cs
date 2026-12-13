using UnityEngine;

[CreateAssetMenu(fileName = "Cookware", menuName = "SO/Cookware")]
public class CookwareSO : ScriptableObject
{
    public int _totalAllowedInstances;
    public int _allowedInstancesLeft;
    public GameObject _cookwareType;
    public string cookwarePrompt;
    public bool _floorOnly;
    public bool _ceilingOnly;
}