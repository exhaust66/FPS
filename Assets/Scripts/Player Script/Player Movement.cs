using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController characterController;

    private Vector3 moveDirection;
    
    public float speed = 5f;
    private float gravity = 20f;

    public float jump_force = 10f;
    private float vertical_velocity;
     
    private void Awake()
    {
         characterController = GetComponent<CharacterController>();
    }
    private void Update()
    {
        MovePlayer();
        PlayerJump();
    }
    private void MovePlayer()
    {
        moveDirection = new Vector3(
                        Input.GetAxis(Axis.HORIZONTAL), 
                        0f,
                        Input.GetAxis(Axis.VERTICAL));
        moveDirection = transform.TransformDirection(moveDirection);

        ApplyGravity();

        characterController.Move(moveDirection * speed * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        vertical_velocity -= gravity * Time.deltaTime;

        moveDirection.y = vertical_velocity * Time.deltaTime;
    }
    void PlayerJump()
    {
        if (characterController.isGrounded && Input.GetKeyDown(KeyCode.Space)  )
        {
            vertical_velocity = jump_force;
        }
    }
}
