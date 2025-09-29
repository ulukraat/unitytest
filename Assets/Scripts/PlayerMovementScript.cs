using UnityEngine;
using System;

public class PlayerMovementScript : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 10f;
    public Animator animator;
    public float gravity = -7f;
    Vector3 velocity;
    bool isGrounded;
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        float movementMagnitude = new Vector2(x, z).magnitude;
        animator.SetFloat("speed", movementMagnitude);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
