using UnityEngine;

public class PlayerSprintAndCrouch : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private Transform look_root;

    public float sprint_speed = 10f;
    public float move_speed = 5f;
    public float crouch_speed = 2f;

    private float stand_height = 1.6f;
    private float crouch_height = 1f;

    public bool is_crouching;

    private PlayerFootSteps player_foot_steps;

    private float sprint_volume = 1f;
    private float crouch_volume = 0.1f; 
    private float walk_volume_min = 0.2f, walk_volume_max = 0.6f;

    private float walk_step_distance = 0.4f;
    private float sprint_step_distance = 0.25f;
    private float crouch_step_distance = 0.6f;
    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        look_root = transform.GetChild(0);  

        player_foot_steps = GetComponentInChildren<PlayerFootSteps>();

    }

    private void Start()
    {
        player_foot_steps.volume_min = walk_volume_min;
        player_foot_steps.volume_max = walk_volume_max;
        player_foot_steps.step_distance = walk_step_distance;

    }
    private void Update()
    {
        Sprint();
        Crouch();
    }
    
    void Sprint()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !is_crouching)
        {
            playerMovement.speed = sprint_speed;

            player_foot_steps.step_distance = sprint_step_distance;
            player_foot_steps.volume_min = sprint_volume;
            player_foot_steps.volume_max= sprint_volume;
        }
        if(Input.GetKeyUp(KeyCode.LeftShift) && !is_crouching)
        {
            playerMovement.speed = move_speed;

            player_foot_steps.step_distance = walk_step_distance;
            player_foot_steps.volume_min = walk_volume_min;
            player_foot_steps.volume_max = walk_volume_max;

        }
    }
    void Crouch()
    {
        if (Input.GetKeyDown(KeyCode.C)) {
            if (is_crouching)
            {
                look_root.localPosition = new Vector3(0f, stand_height, 0f);
                playerMovement.speed = move_speed;

                player_foot_steps.step_distance = walk_step_distance;
                player_foot_steps.volume_min = walk_volume_min;
                player_foot_steps.volume_max = walk_volume_max;

                player_foot_steps.step_distance = crouch_step_distance;
                player_foot_steps.volume_min= crouch_volume;
                player_foot_steps.volume_max = crouch_volume;

                is_crouching = false;
            }
            else
            {
                look_root.localPosition = new Vector3(0f, crouch_height, 0f);
                playerMovement.speed = crouch_speed;

                player_foot_steps.step_distance = crouch_step_distance;
                player_foot_steps.volume_min = crouch_volume;
                player_foot_steps.volume_max = crouch_volume;

                is_crouching = true;
            }
        }
    }
}
