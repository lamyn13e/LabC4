using UnityEngine;

public class GlobalAudioController : MonoBehaviour
{
    bool muted = false;

    void Update()
    {
        // Nhấn M: Mute / Unmute
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            AudioListener.volume = muted ? 0f : 1f;
            Debug.Log("Mute: " + muted);
        }

        // Nhấn P: Pause / Resume toàn bộ audio
        if (Input.GetKeyDown(KeyCode.P))
        {
            AudioListener.pause = !AudioListener.pause;
            Debug.Log("Pause: " + AudioListener.pause);
        }
    }
}

