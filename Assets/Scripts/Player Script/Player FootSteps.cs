using System;
using UnityEngine;

public class PlayerFootSteps : MonoBehaviour
{
    private AudioSource footstep_sound;

    [SerializeField]
    private  AudioClip[] footstep_clips;

    private CharacterController characterController;

    [HideInInspector]
    public float volume_min, volume_max;

    private float accumulated_distance;

    [HideInInspector]
    public float step_distance;

    private void Awake()
    {
        characterController = GetComponentInParent<CharacterController>();
        footstep_sound = GetComponent<AudioSource>();
    }

    private void Update()
    {
        CheckToPlayFootStepSound();
    }

    private void CheckToPlayFootStepSound()
    {
        if (!characterController.isGrounded) return;

        if (characterController.velocity.sqrMagnitude > 0)
        {
            accumulated_distance += Time.deltaTime;

            if (accumulated_distance > step_distance) {

                footstep_sound.clip = footstep_clips[UnityEngine.Random.Range(0, footstep_clips.Length)];
                footstep_sound.volume = UnityEngine.Random.Range(volume_min, volume_max);
                footstep_sound.Play();

                accumulated_distance = 0;
            }
        }
        else
        {
            accumulated_distance = 0;
        }
    }
}
