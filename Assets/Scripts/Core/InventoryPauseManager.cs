using UnityEngine;

public class InventoryPauseManager : MonoBehaviour
{
    private bool InvetoryPause = false;

    public void Pause() {
        InvetoryPause = true;
    }    

    public void Unpause() {
        InvetoryPause = false;
    }

    public bool IsPaused() {
        return InvetoryPause;
    }

}
