using UnityEngine;
using UnityEngine.Video;

public class VideoEvents : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endPanel;

    void Start()
    {
        // Ẩn panel lúc đầu
        endPanel.SetActive(false);

        // Gán event
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        // Chuẩn bị video
        videoPlayer.Prepare();
    }

    void OnPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared → Play");
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video finished!");
        endPanel.SetActive(true);
    }
}

