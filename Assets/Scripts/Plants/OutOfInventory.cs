using UnityEngine;
using System.Collections.Generic;
using System.Net.Http.Headers;

public class OutOfInventory : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] ingredientPrefabs;
    [SerializeField] private AudioClip glassBreakSound;
    [SerializeField] private AudioClip itemDropSound;
    private Dictionary<string, GameObject> ingredientDictionary;

    void Awake() {
        ingredientDictionary = new Dictionary<string, GameObject>();
        foreach (var prefab in ingredientPrefabs)
            ingredientDictionary[prefab.name] = prefab;
    }

    private void OnTriggerEnter2D(Collider2D collider) {
        if (collider.gameObject.CompareTag("Ingredient")) {
            CreateIngredient(collider.gameObject.name);
            Destroy(collider.gameObject);
        }
    }

    private void CreateIngredient(string _type) {
        string type = RemoveSuffix(_type);
        
        if ( type == "Potion") {
            SoundManager.instance.PlaySound(glassBreakSound);
            return;  
        }

        SoundManager.instance.PlaySound(itemDropSound);
        if (ingredientDictionary.TryGetValue(type, out GameObject prefab))
        {
            Instantiate(prefab, player.position, Quaternion.identity);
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
