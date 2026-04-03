using System.Collections.Generic;
using UnityEngine;

public class Wand : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private AudioClip glassBreakSound;
    private Dictionary<string, int> properties;
    private Color potionColor;


    private void OnTriggerEnter2D(Collider2D collision) {
        if ( collision.gameObject.CompareTag("Ingredient") && RemoveSuffix(collision.gameObject.name) == "Potion") {
            SoundManager.instance.PlaySound(glassBreakSound);
            properties = collision.GetComponent<Potion>().GetProperties();
            potionColor = collision.GetComponent<Potion>().GetColor();
            weapon.GetProperties( properties, potionColor);
            Destroy(collision.gameObject);
        }
    }

    private string RemoveSuffix(string name) {
        int index = name.IndexOf("(Clone)");
        if (index > 0)
            return name.Substring(0, index);
        return name;
    }
}
