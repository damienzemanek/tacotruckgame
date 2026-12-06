using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CookWareGeneration : MonoBehaviour
{
   // [SerializeField] public List<CookingUtensilScriptSOVar> _randomCookwareObjects = new List<CookingUtensilScriptSOVar>();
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
         //   _randomCookwareObjectsInt = Random.Range(0,_randomCookwareObjects.Count);
           // _cookwarePrefab = _randomCookwareObjects[_randomCookwareObjectsInt]._cookwareType;
           //_randomCookwareObjects[_randomCookwareObjectsInt]._allowedInstancesLeft --;
            Instantiate(_cookwarePrefab, _cookwareLocationsLeft[_randomLocation]);
            _cookwareLocationsLeft.RemoveAt(_randomLocation); 
        }
    }

}
