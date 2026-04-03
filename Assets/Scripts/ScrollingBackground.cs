using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class ScrollingBackground : MonoBehaviour
{
    public float movementSpeed;
    private float horizontal = 0;
    private float vertical = 0;

    public GameObject player;
    private Rigidbody2D playerRb;
    private Renderer rend;

    private Vector2 offset = Vector2.zero;

    void Awake() {
        rend = GetComponent<Renderer>();     
        playerRb = player.GetComponent<Rigidbody2D>();
    }

    void Update() {
        transform.position = player.transform.position;

        horizontal = (Mathf.Abs(playerRb.velocity.x) > 0) ? Mathf.Sign(playerRb.velocity.x) * movementSpeed : 0;
        vertical = (Mathf.Abs(playerRb.velocity.y) > 0) ? Mathf.Sign(playerRb.velocity.y) * movementSpeed : 0;

        Vector2 movement = new Vector2(horizontal, vertical);

        if (movement.magnitude > 0)
            movement = movement.normalized * movementSpeed;

        offset += movement * Time.deltaTime;
        rend.material.mainTextureOffset = offset;
    }
}
