using UnityEngine;
using UnityEngine.UI;


public class ScoreCounter : MonoBehaviour
{
    public float multiplierPeriod;
    private Text scoreText;
    private Text multiText;
    private InventoryPauseManager pauseManager;


    private float scoreTotal = 0;
    private float multiplier = 1;
    private float timer;
    private int kills;


    private void Awake() {
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();
        scoreText = transform.GetChild(0).GetComponent<Text>();
        multiText = transform.GetChild(1).GetComponent<Text>();
        timer = 0;
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) return;

        scoreText.text = ((int)scoreTotal).ToString();
        multiText.text = multiplier.ToString() + "x";

        UpdateMultiplier();
        timer += Time.deltaTime;
    }

    private void UpdateMultiplier() {
        if ( timer > multiplierPeriod ) 
            ResetMultiplier();

        if ( kills == 4 ) multiplier = 1.1f;
        else if ( kills == 8 ) multiplier = 1.3f;
        else if ( kills == 16 ) multiplier = 1.6f;
        else if ( kills == 32 ) multiplier = 2f;
    }

    public void ResetMultiplier() {
        multiplier = 1;
        kills = 0;
        timer = 0;
    }

    public void AddScore( int _score ) {
        scoreTotal += _score * multiplier;
        kills ++;
        timer = 0;
    }

    public int GetLevel() {
        return (int)scoreTotal / 100 + 1;
    }

    public float GetScore(){
        return scoreTotal;
    }
}
