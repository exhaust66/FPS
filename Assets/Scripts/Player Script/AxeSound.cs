using UnityEngine;

public class AxeSound : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip[] audioClip;

    void PlayWhooshSound()
    {
        audioSource.clip = audioClip[Random.Range(0, audioClip.Length)];
        audioSource.Play();
    }
}
