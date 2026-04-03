using UnityEngine;
using System.Collections.Generic;

public class SpawnIngredient : MonoBehaviour
{
    public GameObject[] ingredientPrefabs;

    private Dictionary<string, GameObject> ingredientDictionary;

    void Awake() {
        ingredientDictionary = new Dictionary<string, GameObject>();
        foreach (var prefab in ingredientPrefabs)
            ingredientDictionary[prefab.name] = prefab;
    }

   public void CreateIngredient(string _type) {
        string type = RemoveSuffix(_type);
        if (ingredientDictionary.TryGetValue(type, out GameObject prefab))
        {
            Instantiate(prefab, transform.position, Quaternion.identity);
        }
        else
        {
            Debug.LogError("Ingredient not found: " + type);
        }
    }

    private string RemoveSuffix(string name) {
        int index = name.IndexOf("(Clone)");
        if (index > 0)
            return name.Substring(0, index);
        return name;
    }
}
