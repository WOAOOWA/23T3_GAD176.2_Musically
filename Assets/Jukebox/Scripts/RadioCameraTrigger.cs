using UnityEngine;

public class RadioCameraTrigger : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera radioCamera;

    private void Start()
    {
        radioCamera.gameObject.SetActive(false);
        playerCamera.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCamera.gameObject.SetActive(false);
            radioCamera.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            radioCamera.gameObject.SetActive(false);
            playerCamera.gameObject.SetActive(true);
        }
    }
}

