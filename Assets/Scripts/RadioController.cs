using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;



public class RadioController : MonoBehaviour
{
   [Header("List of Tracks")]
 [SerializeField] private Track[] audioTracks; //creates an list or an array of audio tracks as shown by the square brackets
 private int trackIndex; //keeps count of how many tracks there is down the list

 [Header("Text UI")]
 [SerializeField] private TextMeshPro trackTextUI;
   
   private AudioSource radioAudioSource;

   private void start()
   {
        radioAudioSource = GetComponent<AudioSource>();

        trackIndex = 0;
        radioAudioSource.clip = audioTracks[trackIndex].trackAudioClip; //calls to our scriptable object, placing the specifc audio clip
        trackTextUI.text = audioTracks[trackIndex].name;
   }

   public void SkipForwardButton()
   {
    if (trackIndex < audioTracks.Length - 1)
    {
        trackIndex++;//moves forward in the index by one
        UpdateTrack(trackIndex);
    }
    
   }

   public void SkipBackwardsButton()
   {
    if (trackIndex >= 1) // only go backwards if the track index is greater or equal to one in order to go back to one
    {
        trackIndex--;
        UpdateTrack(trackIndex);
    }
    
    
   }

   void UpdateTrack(int index)
   {
    
     radioAudioSource.clip = audioTracks[index].trackAudioClip;
     trackTextUI.text = audioTracks[index].name;

   }

   public void AudioVolume(float volume)
   {
     radioAudioSource.volume = volume;
   }

   public void PlayAudio()
   {
        radioAudioSource.Play();
   }

   public void PauseAudio()
   {
        radioAudioSource.Pause();
   }

   public void StopAudio()
   {
        radioAudioSource.Stop();
   }



}
