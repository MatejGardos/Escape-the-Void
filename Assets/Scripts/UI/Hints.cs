using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;


public class Hints : MonoBehaviour
{
    [SerializeField] private GameObject tabImg;
    [SerializeField] private GameObject eImg;
    [SerializeField] private GameObject pickupBtn;
    [SerializeField] private GameObject traderBtn;

    private InputDevice currentDevice = null;

    private void Awake() {
        tabImg.SetActive(false);
        eImg.SetActive(false);
        pickupBtn.SetActive(false);
        traderBtn.SetActive(false);

        currentDevice = InputSystem.devices.FirstOrDefault(device => device.enabled && device.wasUpdatedThisFrame);
    }

    public void EnableTab() {
        if ( currentDevice is Touchscreen) {
            pickupBtn.SetActive(false);
            traderBtn.SetActive(true);
        } else {
            eImg.SetActive(false); // trurn off "E"
            tabImg.SetActive(true);
        }

    }

    public void DisableTab() {
        if ( currentDevice is Touchscreen)
            traderBtn.SetActive(false);
        else
            tabImg.SetActive(false);
    }

    public void EnableE() {
        if ( currentDevice is Touchscreen) {
            if ( !traderBtn.activeInHierarchy )
                pickupBtn.SetActive(true);
        } else {
            if ( !tabImg.activeInHierarchy )
                eImg.SetActive(true);
        }

    }

    public void DisableE() {
        if ( currentDevice is Touchscreen)
            pickupBtn.SetActive(false);
        else
            eImg.SetActive(false);
    }

}
