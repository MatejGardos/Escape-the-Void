using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] GameObject gameOverScreen;
    [SerializeField] GameObject pauseScreen;
    [SerializeField] GameObject controlsScreen;

    private void Start() {
        gameOverScreen.SetActive(false);
        pauseScreen.SetActive(false);
        controlsScreen.SetActive(false);
    }

    private void Update() {
        if ( Input.GetKeyDown(KeyCode.Escape)) {
            if ( pauseScreen.activeInHierarchy )
                PauseGame( false );
            else
                PauseGame( true );
        }
    }

    public void PauseGame( bool status ) {
        if ( gameOverScreen.activeInHierarchy ) return;

        pauseScreen.SetActive(status);

        if ( status )
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }

     public void Control() {
        if ( controlsScreen.activeInHierarchy )
            controlsScreen.SetActive(false);
        else
            controlsScreen.SetActive(true);
    }

    public void SoundVolume() {
        SoundManager.instance.ChangeSoundVolume(0.1f);
    }

    public void MusicVolume() {
        SoundManager.instance.ChangeMusicVolume(0.1f);
    }

    public void Play() {
        PauseGame(false);
        SceneManager.LoadScene(1);
    }

    public void GameOverUI() {
        gameOverScreen.SetActive(true);
    }

    public void Restart() {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void MainMenu() {
        SceneManager.LoadScene(0);   
    }

    public void Quit() {
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}
