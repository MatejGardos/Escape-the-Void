using UnityEngine;

public class AlchemyMachine : MonoBehaviour
{
    [SerializeField] private Transform potionSpawnPos;
    [SerializeField] private GameObject potionPrefab;
    [SerializeField] private AudioClip crushSound;

    private GameObject potion = null;
    private bool potionInMachine;

    private void Update() {
        if ( potion && Vector2.Distance(potion.transform.position, potionSpawnPos.position) > 1 ) {
            potionInMachine = false;
            potion = null;
        }
    }

    public void SpawnPotion() {
        potion = Instantiate(potionPrefab, potionSpawnPos.transform.position, Quaternion.identity);
        potionInMachine = true;
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if ( collision.gameObject.CompareTag("Ingredient") ) {
            string type = RemoveSuffix(collision.gameObject.name);

            if ( type == "Potion" || !potionInMachine ) return;

            SoundManager.instance.PlaySoundWithRandomPitch(crushSound);
            potion.gameObject.GetComponent<Potion>().AddIngredient(type);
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
