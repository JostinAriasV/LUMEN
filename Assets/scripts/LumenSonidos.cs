using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LumenSonidos : MonoBehaviour
{
    [Header("Sonidos del personaje")]
    public AudioClip sonidoPisada;

    [Header("Configuracion")]
    [Range(0f, 1f)]
    public float volumenPisada = 0.8f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void ReproducirPisada()
    {
        // No reproducir sonidos con el juego pausado
        if (Time.timeScale == 0f)
            return;

        if (sonidoPisada == null)
            return;

        // Variar ligeramente el tono
        audioSource.pitch = Random.Range(0.95f, 1.05f);

        // Reproducir una pisada
        audioSource.PlayOneShot(
            sonidoPisada,
            volumenPisada
        );
    }
}