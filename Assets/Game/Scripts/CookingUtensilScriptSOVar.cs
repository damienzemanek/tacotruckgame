using UnityEngine;

[CreateAssetMenu(fileName = "CookingUtensilScriptSOVar", menuName = "Scriptable Objects/CookingUtensilScriptSOVar")]
public class CookingUtensilScriptSOVar : ScriptableObject
{
    public int _heightUnits;

    public int _widthUnits;

    public int _allowedInstances;

    public int _allowedInstancesLeft;

    public bool _grounded;

    public GameObject _cookwareType;
}
