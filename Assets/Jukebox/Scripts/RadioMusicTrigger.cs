using UnityEngine;

public class RadioMusicTrigger : MonoBehaviour
{
    [Header("Inventory Objects")]
    [SerializeField] private GameObject music1Object;
    [SerializeField] private GameObject music2Object;
    [SerializeField] private GameObject music3Object;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip music1Clip;
    [SerializeField] private AudioClip music2Clip;
    [SerializeField] private AudioClip music3Clip;

    private AudioSource audioSource;
    private bool playerInside;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f; // 3D sound from radio
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            UpdateRadioMusic();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            audioSource.Stop();
            audioSource.clip = null;
        }
    }

    private void Update()
    {
        if (!playerInside)
            return;

        UpdateRadioMusic();
    }

    private void UpdateRadioMusic()
    {
        AudioClip targetClip = null;

        if (music1Object.activeInHierarchy)
        {
            targetClip = music1Clip;
        }
        else if (music2Object.activeInHierarchy)
        {
            targetClip = music2Clip;
        }
        else if (music3Object.activeInHierarchy)
        {
            targetClip = music3Clip;
        }

        if (targetClip == null)
        {
            audioSource.Stop();
            return;
        }

        if (audioSource.clip == targetClip)
            return;

        audioSource.Stop();
        audioSource.clip = targetClip;
        audioSource.Play();
    }
}
