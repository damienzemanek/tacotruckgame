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
        }
        _cookwareLocationsLeft = _possibleCookwareLocations;

      for(int f = _randomCookwareObjects.Count - 1; f >= 0; f--)
    {
        int _remaining = Mathf.Max(0, _randomCookwareObjects[f]._totalAllowedInstances);
            _randomCookwareObjects[f]._allowedInstancesLeft = _remaining;

        int _maxAttempts = _cookwareLocationsLeft.Count;
            int _attempts = 0;
        while (_remaining > 0 && _cookwareLocationsLeft.Count > 0 && _attempts < _maxAttempts)
    {
    _attempts++;
    if (_cookwareLocationsLeft.Count <= 0)
        {
            break;
        }

    int _randomLocation = Random.Range(0, _cookwareLocationsLeft.Count);

    if (_randomCookwareObjects[f]._floorOnly && !_cookwareLocationsLeft[_randomLocation].CompareTag("Bottom"))
    {
        continue;
    }
        if (_randomCookwareObjects[f]._ceilingOnly && !_cookwareLocationsLeft[_randomLocation].CompareTag("Top"))
    {
        continue;
    }

    _cookwarePrefab = _randomCookwareObjects[f]._cookwareType;

    Instantiate(_cookwarePrefab,_cookwareLocationsLeft[_randomLocation].position,_cookwareLocationsLeft[_randomLocation].rotation);

                _remaining--;
                _randomCookwareObjects[f]._allowedInstancesLeft = _remaining;
                _cookwareLocationsLeft.RemoveAt(_randomLocation);
    }    
    }
    }

}
