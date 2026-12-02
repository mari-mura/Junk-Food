using UnityEngine;

public class RadarDebugListener : MonoBehaviour
{
    [SerializeField] private Radar radar;

    private void OnEnable()
    {
        radar.OnReveal += LogReveal;
        radar.OnReleased += LogRelease;
    }

    private void OnDisable()
    {
        radar.OnReveal -= LogReveal;
        radar.OnReleased -= LogRelease;
    }

    private void LogReveal(string levelId, int difficulty, Vector2 position)
    {
        Debug.Log("Revealed " + levelId + " (difficulty " + difficulty + ") at " + position);
    }

    private void LogRelease()
    {
        Debug.Log("Radar released");
    }
}