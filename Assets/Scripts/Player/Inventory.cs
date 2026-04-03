using System.Linq;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Canvas canvasInventory;
    [SerializeField] private Hints hints = null;

    private string invisibleLayer = "Invisible";
    private string inventoryLayer = "Inventory";
    private InventoryPauseManager pauseManager;

    public PlayerMovement player;
    public AlchemyMachine alchemyMachine;

    private Trader trader = null;
    private bool canSpawnPotion = true;


    private void Awake() {
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
        canvasInventory.enabled = false;
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) return;

        GetTrader();
        if ( player.TraderInRange())
            hints.EnableTab();
        else
            hints.DisableTab();
    }

    public void EnableInvetory() {
        canvas.enabled = false;
        canvasInventory.enabled = true;
        
        transform.GetChild(2).gameObject.SetActive(true); // enable Table

        if ( player.TraderInRange() )
            Alchemy(true); // enable Alchemy
        else
            transform.GetChild(5).gameObject.SetActive(true); // enable Wand

        GameObject[] inventoryItems = GameObject.FindGameObjectsWithTag("Inventory");
        GameObject[] ingredientItems = GameObject.FindGameObjectsWithTag("Ingredient");
        GameObject[] items = inventoryItems.Concat(ingredientItems).ToArray();

        foreach (var item in items) {
            SpriteRenderer spriteRenderer = item.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = inventoryLayer;
        }
    }   

    public void DisableInventory() {
        canvasInventory.enabled = false;
        canvas.enabled = true;

        GameObject[] inventoryItems = GameObject.FindGameObjectsWithTag("Inventory");
        GameObject[] ingredientItems = GameObject.FindGameObjectsWithTag("Ingredient");
        GameObject[] items = inventoryItems.Concat(ingredientItems).ToArray();

        foreach (var item in items) {
            SpriteRenderer spriteRenderer = item.GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = invisibleLayer;
        }

        transform.GetChild(2).gameObject.SetActive(false); // disable Table
        transform.GetChild(5).gameObject.SetActive(false); // disable Wand
        Alchemy(false); // disable Alchemy

        if ( player.TraderInRange() )
            StartCoroutine(trader.Leave());

    }

    private void GetTrader() {
        if ( trader != null ) return;

        trader = GameObject.FindAnyObjectByType<Trader>();
        if ( trader != null )
            canSpawnPotion = true;
    } 

    private void Alchemy( bool enable ) {
        transform.GetChild(6).gameObject.SetActive(enable);
        
        if ( enable && canSpawnPotion ) {
            canSpawnPotion = false;
            alchemyMachine.SpawnPotion();
        }
    }
}
