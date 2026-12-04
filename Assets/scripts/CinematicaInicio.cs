using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class CinematicaInicio : MonoBehaviour
{
    public string siguienteEscena = "nivel1";

    private VideoPlayer video;

    void Awake()
    {
        video = GetComponent<VideoPlayer>();
        video.loopPointReached += FinalizarVideo;
    }

    void FinalizarVideo(VideoPlayer reproductor)
    {
        SceneManager.LoadScene(siguienteEscena);
    }

    void OnDestroy()
    {
        video.loopPointReached -= FinalizarVideo;
    }
}