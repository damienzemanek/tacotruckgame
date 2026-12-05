using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CookWareGeneration : MonoBehaviour
{
    [SerializeField] public List<CookingUtensilScriptSOVar> _randomCookwareObjects = new List<CookingUtensilScriptSOVar>();
     [SerializeField] public List<GameObject> _utensilColumn = new List<GameObject>();
     [SerializeField] public List<GameObject> _utensilChildren = new List<GameObject>();
    [SerializeField] public List<Transform> _possibleCookwareLocations = new List<Transform>();
      [SerializeField] public List<Transform> _cookwareLocationsLeft = new List<Transform>();
        public int _randomLocation;
        public int _randomCookwareObjectsInt;
    public GameObject _cookwarePrefab;
    void Awake()
    {
    
    }
    void Start()
    {
        RamdomizeCookwareLocation();
    }

    void RamdomizeCookwareLocation()
    {

        for(int i = _utensilColumn.Count; i > 0; i--)
        {
            
            Debug.Log(_cookwareLocationsLeft[i]);
            _cookwareLocationsLeft = _possibleCookwareLocations;
            _randomLocation = UnityEngine.Random.Range(0,_cookwareLocationsLeft.Count);
            _randomCookwareObjectsInt = UnityEngine.Random.Range(0,_randomCookwareObjects.Count);
            _cookwarePrefab = _randomCookwareObjects[_randomCookwareObjectsInt]._cookwareType;
            _randomCookwareObjects[_randomCookwareObjectsInt]._allowedInstancesLeft --;
            Instantiate(_cookwarePrefab, _cookwareLocationsLeft[_randomLocation]);
            _cookwareLocationsLeft.RemoveAt(_randomLocation); 
        }
    }

}
