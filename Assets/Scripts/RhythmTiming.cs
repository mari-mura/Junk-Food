using UnityEngine;

public class RhythmTiming : MonoBehaviour
{
    [SerializeField] private AudioSource music;
    [SerializeField] private float bpm = 130f;

    public float SongTime => (float)music.timeSamples / music.clip.frequency;

    // script for us to put offset if need be
}