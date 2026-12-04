using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class VideoWeb : MonoBehaviour
{
    public string nombreVideo;

    private VideoPlayer video;

    void Awake()
    {
        video = GetComponent<VideoPlayer>();

        video.source = VideoSource.Url;

        video.url = Application.streamingAssetsPath
                    + "/" + nombreVideo;
    }

    void Start()
    {
        video.Play();
    }
}