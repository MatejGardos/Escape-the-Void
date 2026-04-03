using UnityEngine;
using UnityEngine.UI;


public class HealthBar : MonoBehaviour
{
    public Health playerHealth;

    public Image[] hearths;
    public Sprite fullHeath;
    public Sprite halfHeath;
    public Sprite emptyHeath;

    private void Update() {
        for (int i = 0; i < hearths.Length; i++) {
            if ( i < playerHealth.maxHealth )
                hearths[i].enabled = true;
            else
                hearths[i].enabled = false;

            if ( i < playerHealth.health - 0.5f )
                hearths[i].sprite = fullHeath;
            else if ( i < playerHealth.health )
                hearths[i].sprite = halfHeath;
            else
                hearths[i].sprite = emptyHeath;
        }    
    }

}
