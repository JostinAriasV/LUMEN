using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(VideoPlayer))]
public class CinematicaFinal : MonoBehaviour
{
    public string escenaInicio = "Inicio";

    private VideoPlayer videoPlayer;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    void OnEnable()
    {
        videoPlayer.loopPointReached += TerminarCinematica;
    }

    void OnDisable()
    {
        videoPlayer.loopPointReached -= TerminarCinematica;
    }

    void TerminarCinematica(VideoPlayer video)
    {
        LumenVida.ReiniciarProgreso();

        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaInicio);
    }
}