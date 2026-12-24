using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CookWareGeneration : MonoBehaviour
{
<<<<<<< HEAD
   [SerializeField] public List<CookwareSO> _randomCookwareObjects = new List<CookwareSO>();
    [SerializeField] public List<Transform> _possibleCookwareLocations = new List<Transform>();
    [SerializeField] public List<Transform> _cookwareLocationsLeft = new List<Transform>();
    [SerializeField] public GameObject _locationsEmpty;
    public int _randomLocation;
    public int _cookwareObjectsInt = 0;
    public int _cookwareLeft;
    public GameObject _cookwarePrefab;
    void Awake()
    {
      
        _possibleCookwareLocations.AddRange(_locationsEmpty.GetComponentsInChildren<Transform>());
        _possibleCookwareLocations.Remove(_locationsEmpty.transform);
        for(int f = 0; f < _randomCookwareObjects.Count; f++)
        {
            _randomCookwareObjects[f]._allowedInstancesLeft = 0;
            _randomCookwareObjects[f]._allowedInstancesLeft = _randomCookwareObjects[f]._totalAllowedInstances;
=======
    [SerializeField] public List<CookingUtensilScriptSOVar> _randomCookwareObjects = new List<CookingUtensilScriptSOVar>();
    [SerializeField] public List<Transform> _possibleCookwareLocations = new List<Transform>();
    [SerializeField] public List<Transform> _cookwareLocationsLeft = new List<Transform>();
        public int _randomLocation;
        public int _randomCookwareObjectsInt;
    public GameObject _cookwarePrefab;
    void Awake()
    {
        
        _cookwareLocationsLeft = _possibleCookwareLocations;
        RamdomizeCookwareLocation();
    }

    void RamdomizeCookwareLocation()
    {

        for(int i = _cookwareLocationsLeft.Count; i > 0; i--)
        {
            
            _randomLocation = Random.Range(0,_cookwareLocationsLeft.Count);
            _randomCookwareObjectsInt = Random.Range(0,_randomCookwareObjects.Count);
            _cookwarePrefab = _randomCookwareObjects[_randomCookwareObjectsInt]._cookwareType;
            _randomCookwareObjects[_randomCookwareObjectsInt]._allowedInstancesLeft --;
            Instantiate(_cookwarePrefab, _cookwareLocationsLeft[_randomLocation]);
            _cookwareLocationsLeft.RemoveAt(_randomLocation); 
>>>>>>> parent of 3469778 (change???)
        }
        _cookwareLocationsLeft = _possibleCookwareLocations;

      for(int f = _randomCookwareObjects.Count - 1; f >= 0; f--)
    {
        int _remaining = Mathf.Max(0, _randomCookwareObjects[f]._totalAllowedInstances);
            _randomCookwareObjects[f]._allowedInstancesLeft = _remaining;

        while (_remaining > 0 && _cookwareLocationsLeft.Count > 0)
{
    int _validLocationCount = 0;

    for (int i = 0; i < _cookwareLocationsLeft.Count; i++)
    {
        Transform location = _cookwareLocationsLeft[i];

        if (_randomCookwareObjects[f]._floorOnly && !location.CompareTag("Bottom"))
            continue;

        if (_randomCookwareObjects[f]._ceilingOnly && !location.CompareTag("Top"))
            continue;

        _validLocationCount++;
    }

    if (_validLocationCount == 0)
        break;

    int _randomValidLocation = Random.Range(0, _validLocationCount);

    for (int i = 0; i < _cookwareLocationsLeft.Count; i++)
    {
        Transform location = _cookwareLocationsLeft[i];

        if (_randomCookwareObjects[f]._floorOnly && !location.CompareTag("Bottom"))
            continue;

        if (_randomCookwareObjects[f]._ceilingOnly && !location.CompareTag("Top"))
            continue;

        if (_randomValidLocation > 0)
        {
            _randomValidLocation--;
            continue;
        }

        _randomLocation = i;
        break;
    }

    _cookwarePrefab = _randomCookwareObjects[f]._cookwareType;

    Instantiate(
        _cookwarePrefab,
        _cookwareLocationsLeft[_randomLocation].position,
        _cookwareLocationsLeft[_randomLocation].rotation
    );

    _remaining--;
    _randomCookwareObjects[f]._allowedInstancesLeft = _remaining;

    _cookwareLocationsLeft.RemoveAt(_randomLocation);
}
    }
    }

}
