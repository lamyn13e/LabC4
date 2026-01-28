using UnityEngine;
using UnityEngine.Video;

public class RenderVideoController : MonoBehaviour
{
    public VideoPlayer player;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            player.Play();
            Debug.Log("RenderTexture video play");
        }
    }
}
