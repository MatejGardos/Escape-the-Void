using UnityEngine;
using UnityEngine.UI;


public class ScoreText : MonoBehaviour
{
    [SerializeField] private ScoreCounter score = null;
    private Text txt;
    private int currentScore = 0;

    private void Awake() {
        txt = GetComponent<Text>();
    }

    private void Update() {
        UpdateScore();
    }

    private void UpdateScore() {
        int highscore = PlayerPrefs.GetInt("Highscore", 0);

        if ( score == null ) {
            txt.text = "Highscore: " + highscore.ToString() ;
            return;
        }
        currentScore = (int)score.GetScore();

        if ( highscore <= currentScore ) {
            PlayerPrefs.SetInt("Highscore", currentScore);
            txt.text = "New Highscore: " + currentScore.ToString() ;
        }
        else
            txt.text = "Score: " + currentScore.ToString() ;


    }
}
