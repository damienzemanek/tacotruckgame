using System;
using System.Collections.Generic;
using DesignPatterns.CreationalPatterns;
using EMILtools.Design_Patterns.Creational_Patterns.CreationalPatterns;
using EMILtools.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentConfigurationDataHolder : PersistantReplacerSingleton<PersistentConfigurationDataHolder>
{
    public float highestScore = 0f;
    public IngredientCombinationDb ingredientCombinationDb;
    public IngredientCombinationDb combinerCombinationsDb;

    private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
    private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!Fastest.HasInstance) return;
        CursorEX.Set(true, CursorLockMode.Confined);
        Fastest.Instance.UpdateFastest(highestScore);
    }
}
