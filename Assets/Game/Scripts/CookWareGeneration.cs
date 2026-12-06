using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CookWareGeneration : MonoBehaviour
{
   [SerializeField] public List<CookwareSO> _randomCookwareObjects = new List<CookwareSO>();
    [SerializeField] public List<Transform> _possibleCookwareLocations = new List<Transform>();
    [SerializeField] public List<Transform> _cookwareLocationsLeft = new List<Transform>();
    [SerializeField] public GameObject _locationsEmpty;
    public int _randomLocation;
    public int _randomCookwareObjectsInt;
    public GameObject _cookwarePrefab;
    void Awake()
    {
        
        _possibleCookwareLocations.AddRange(_locationsEmpty.GetComponentsInChildren<Transform>());
        _possibleCookwareLocations.Remove(_locationsEmpty.transform);
        for(int f = 0; f < _randomCookwareObjects.Count; f++)
        {
        _randomCookwareObjects[f]._allowedInstancesLeft = 0;
        _randomCookwareObjects[f]._allowedInstancesLeft = _randomCookwareObjects[f]._totalAllowedInstances;
        }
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
             if(_randomCookwareObjects[_randomCookwareObjectsInt]._allowedInstancesLeft > 0)
             {
            _randomCookwareObjects[_randomCookwareObjectsInt]._allowedInstancesLeft --;
            Instantiate(_cookwarePrefab, _cookwareLocationsLeft[_randomLocation].position,_cookwareLocationsLeft[_randomLocation].rotation);
            _cookwareLocationsLeft.RemoveAt(_randomLocation); 
             }
            else
            {
              Debug.Log(_cookwarePrefab + " Is out of Instances"); 
              CheckCookware();   
            }
        }
    }

    void CheckCookware()
    {
        if(_cookwareLocationsLeft.Count > 0)
        {
            RamdomizeCookwareLocation();
        }
    }

}
