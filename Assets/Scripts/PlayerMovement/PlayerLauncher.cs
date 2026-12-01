using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class PlayerLauncher : MonoBehaviour
{

    [SerializeField] private LaunchBar launchBar;
    [SerializeField] private float minSpeed, maxSpeed;
    [SerializeField] private float secondsToFill;
    
    [SerializeField] private AudioSource music;
    [SerializeField, Range(0f, 1f)] private float musicNormalization = 1f / 3f;
    
    private Action<float> onLaunched;
    private bool waiting;
    private bool charging;
    private float heldTime;

    public void Launch(Action<float> speed)
    {
        onLaunched = speed;
        waiting = true;
        charging = false;
        launchBar.Hide();
    }

    private void Update()
    {
        if (waiting == false || Keyboard.current == null)
        {
            return;
        }

        KeyControl key = Keyboard.current.spaceKey;

        if (charging == false)
        {
            if (key.wasPressedThisFrame)
            {
                charging = true;
                heldTime = 0f;
                launchBar.Show();
            }

            return;
        }
        
        heldTime += Time.deltaTime;
        float percent = heldTime/secondsToFill;
        launchBar.SetFill(percent);

        if (key.wasReleasedThisFrame || percent >= 1f)
        {
            waiting = false;
            charging = false;
            launchBar.Hide();
            float speed = Mathf.Lerp(minSpeed, maxSpeed, percent);
            SetMusicSpeed(speed);
            onLaunched(speed);
        }
    }

    private void SetMusicSpeed(float speed)
    {
        if (music == null || music.clip == null)
        {
            return;
        }
        float normalSpeed = Mathf.Lerp(minSpeed, maxSpeed, musicNormalization);
        music.pitch = speed / normalSpeed;
        
        music.Play();
    }
}
