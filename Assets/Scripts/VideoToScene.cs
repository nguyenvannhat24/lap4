using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class VideoToScene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nextScene = "Gameplay";

    void Start()
    {
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        SceneManager.LoadScene(nextScene);
    }
}
