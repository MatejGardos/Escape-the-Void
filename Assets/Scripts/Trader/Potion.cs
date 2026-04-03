using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Potion : MonoBehaviour
{
   private Dictionary<string, int> properties;
   private SpriteRenderer rend;
   private Color potionColor;

   private void Awake() {
        rend = transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>();
   }

   private void Start() {
        // Initialize the dictionary with the required properties
        properties = new Dictionary<string, int>
        {
            { "fire", 0 },
            { "freeze", 0 },
            { "poison", 0 },
            { "explosion", 0 },
            { "pierce", 0 },
            { "numberOfShots", 0 }
        };

        UpdatePotionColor();
    }

    public void AddIngredient(string type) {
        switch (type) {
            case "Jalapeno":
                properties["fire"] ++;
                break;
            case "Snowdrop":
                properties["freeze"] ++;
                break;
            case "Mushroom":
                properties["poison"] ++;
                break;
            case "Pineapple":
                properties["explosion"] ++;
                break;
            case "Bamboo":
                properties["pierce"] ++;
                break;
            case "Grapes":
                properties["numberOfShots"] += 2;
                break;
            default:
                Debug.LogWarning("Unknown ingredient type: " + type);
                break;
        }

        UpdatePotionColor();
    }

    private void UpdatePotionColor() {
        float totalProperties = properties["fire"] + properties["freeze"] + properties["poison"] + properties["explosion"] + properties["pierce"] + properties["numberOfShots"];

        if (totalProperties == 0) {
            potionColor = new Color(135f / 255f, 206f / 255f, 250f / 255f, 1f);
            rend.color = potionColor;
            return;
        }

        float red = (properties["fire"] * 1 + properties["freeze"] * 0.24f +
                    properties["poison"] * 0.39f + properties["explosion"] * 0.86f +
                    properties["pierce"] * 0.27f+ properties["numberOfShots"] * 0.55f) / totalProperties;
        float green = (properties["fire"] * 0 + properties["freeze"] * 0.24f +
                    properties["poison"] * 0.8f + properties["explosion"] * 0.59f +
                    properties["pierce"] * 0.4f + properties["numberOfShots"] * 0)  / totalProperties;
        float blue = (properties["fire"] * 0 + properties["freeze"] * 1 +
                    properties["poison"] * 0.27f + properties["explosion"] * 0 +
                    properties["pierce"] * 0 + properties["numberOfShots"] * 0.55f)  / totalProperties;

        potionColor = new Color(red, green, blue, 1f);
        rend.color = potionColor;
    }

    public Dictionary<string, int> GetProperties() {
        return properties;
    }

    public Color GetColor() {
        return potionColor;
    }

}
