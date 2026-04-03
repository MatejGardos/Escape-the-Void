using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
	[Header ("Movement")]
    public float movementSpeed;

    public Camera mainCamera;
    public GameObject inventory;

    private InputActions input = null;

    private Rigidbody2D rb;
    private Animator anim;
    private Weapon weapon;
    private InventoryPauseManager pauseManager;

    private Vector2 inputVector;
    private bool isShooting = false;
    private bool pickUp = false;
    private bool traderInRange = false;
    Vector2 inputPosition = Vector2.zero;


    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        weapon = GetComponentInChildren<Weapon>();
        pauseManager = GameObject.FindObjectOfType<InventoryPauseManager>();

        input = new InputActions();
    }

    private void OnEnable() {
        input.Movement.Enable();
        input.Movement.Shoot.performed += Shoot;
		input.Movement.Shoot.canceled += Shoot;
		input.Movement.PickUp.performed += PickUp;
		input.Movement.PickUp.canceled += PickUp;
		input.Movement.Inventory.started += Inventory;
    }

    private void OnDisable() {
        input.Movement.Shoot.performed -= Shoot;
		input.Movement.Shoot.canceled -= Shoot;
		input.Movement.PickUp.performed -= PickUp;
		input.Movement.PickUp.canceled -= PickUp;
		input.Movement.Inventory.started -= Inventory;
        input.Movement.Disable();
    }

    private void Update() {
        if ( pauseManager.IsPaused() ) {
            rb.velocity = Vector2.zero;
            return;
        }

		inputVector = input.Movement.Movement.ReadValue<Vector2>();

        anim.SetBool("run", inputVector != Vector2.zero);

        if ( inputVector.x > 0.1f)
			transform.GetChild(0).transform.localScale = Vector3.one;
		else if ( inputVector.x < -0.1f )
			transform.GetChild(0).transform.localScale = new Vector3(-1, 1, 1);

		rb.velocity = new Vector2(inputVector.x * movementSpeed, inputVector.y * movementSpeed);

        weapon.pointerPos = GetPointerInput();

        if ( isShooting )
            weapon.FireProjectile();

    }

    private void Shoot(InputAction.CallbackContext context) {
        if ( context.performed )
            isShooting = true;
        if ( context.canceled )
            isShooting = false;
    }

    private Vector2 GetPointerInput() {
        var currentDevice = InputSystem.devices.FirstOrDefault(device => device.enabled && device.wasUpdatedThisFrame);

        if (currentDevice is Keyboard || currentDevice is Mouse) {
            Vector3 mousePos = input.Movement.MousePos.ReadValue<Vector2>();
            mousePos.z = Camera.main.nearClipPlane;
            inputPosition = (Camera.main.ScreenToWorldPoint(mousePos) - weapon.transform.position).normalized;
        } else if (currentDevice is Touchscreen) {
            inputPosition = input.Movement.JoystickPos.ReadValue<Vector2>();
            if (inputPosition.magnitude > 0.1f)
                inputPosition.Normalize();
        }

        return inputPosition;
    }

    private void PickUp(InputAction.CallbackContext context) {
        if ( context.performed )
            pickUp = true;
        if ( context.canceled )
            pickUp = false;
    }

    public bool CanPickUp() {
        return pickUp;
    }

    private void Inventory(InputAction.CallbackContext context) {
        if (context.started && !pauseManager.IsPaused()) {
            inventory.GetComponent<Inventory>().EnableInvetory();
            mainCamera.transform.position = new Vector3( inventory.transform.position.x, inventory.transform.position.y, mainCamera.transform.position.z);
            pauseManager.Pause();
        } else if ( context.started && pauseManager.IsPaused() ) {
            inventory.GetComponent<Inventory>().DisableInventory();
            pauseManager.Unpause();
            mainCamera.transform.position = new Vector3( transform.position.x, transform.position.y, mainCamera.transform.position.z);
        }
    }

    private void OnTriggerEnter2D (Collider2D collider) {
        if ( collider.gameObject.CompareTag("Trader") )
            traderInRange = true;
    }

    private void OnTriggerExit2D (Collider2D collider) {
        if ( collider.gameObject.CompareTag("Trader") )
            traderInRange = false;
    }

    public bool TraderInRange() {
        return traderInRange;
    }

}
