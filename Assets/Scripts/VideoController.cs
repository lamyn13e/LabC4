using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    public VideoPlayer player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            player.Play();
            Debug.Log("Play video");
        }
    }
}

