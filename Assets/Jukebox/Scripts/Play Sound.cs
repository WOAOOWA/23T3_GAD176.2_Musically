using UnityEngine;

public class PlaySound : MonoBehaviour
{
    public Collider player;
    public AudioSource audioSource;
    public AudioClip audioClip;
    private void OnTriggerEnter(Collider player)
    {
        audioSource.clip = audioClip;
        audioSource.Play();
    }

    private void OnTriggerExit(Collider player)
    {
        audioSource.clip = audioClip;
        audioSource.Stop();
    }
}
