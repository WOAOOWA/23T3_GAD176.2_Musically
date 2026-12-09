using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Track")]
public class Track : ScriptableObject
{
   public AudioClip trackAudioClip;
}
// holds information/audio that I can add to any object and can be called upon
// instead of writing a whole list in the code, can create the audio tracks that can be called upon in a appointed folder