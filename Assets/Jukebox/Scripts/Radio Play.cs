using UnityEngine;

public class RadioPlay : MonoBehaviour
{
    

     [Header("List of Tracks")]
 [SerializeField] private Track[] audioTracks; //creates an list or an array of audio tracks as shown by the square brackets
 private int trackIndex; //keeps count of how many tracks there is down the list
    public AudioSource audioSource;
    public AudioClip audioClip;
    private AudioSource radioAudioSource;
    private void start()
   {
        radioAudioSource = GetComponent<AudioSource>();

        trackIndex = 0;
        radioAudioSource.clip = audioTracks[trackIndex].trackAudioClip; //calls to our scriptable object, placing the specifc audio clip
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Disk"))
        {
            Radio radio = GetComponent<Radio>();
            if (radio != null)
            {
                audioSource.clip = audioClip;
                audioSource.Play();
            }
        }
    }



}
}