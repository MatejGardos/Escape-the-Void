using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class MobileControls : MonoBehaviour
{
    [SerializeField] private Canvas canvas;

    private void Awake() {
        InputDevice currentDevice = InputSystem.devices.FirstOrDefault(device => device.enabled && device.wasUpdatedThisFrame);

        if (currentDevice is Touchscreen) {
            canvas.transform.GetChild(6).gameObject.SetActive(true);
        } else {
            canvas.transform.GetChild(6).gameObject.SetActive(false);
        }
    }
    
    
}
