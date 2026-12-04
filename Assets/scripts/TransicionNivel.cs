using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class TransicionNivel : MonoBehaviour
{
    [Header("Configuracion de transicion")]
    public float duracion = 1.5f;

    private CanvasGroup grupo;
    private bool enTransicion = false;

    void Awake()
    {
        grupo = GetComponent<CanvasGroup>();

        grupo.alpha = 0f;
        grupo.blocksRaycasts = false;
        grupo.interactable = false;
    }

    public void CambiarNivel(
        string escena, LumenVida jugador)
    {
        if (enTransicion || Time.timeScale == 0f)
            return;

        if (jugador == null)
            return;

        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError(
                "No se encuentra la escena: " + escena
            );

            return;
        }

        enTransicion = true;

        StartCoroutine(
            RealizarTransicion(escena, jugador)
        );
    }

    IEnumerator RealizarTransicion(
        string escena, LumenVida jugador)
    {
        // Conservar las vidas de Lumen
        jugador.GuardarVidasParaSiguienteNivel();

        // Mantener el Canvas entre escenas
        DontDestroyOnLoad(gameObject);

        // Detener el juego
        Time.timeScale = 0f;

        grupo.blocksRaycasts = true;

        // Oscurecer lentamente la pantalla
        yield return Fundido(0f, 1f);

        // Cargar el siguiente nivel
        yield return SceneManager.LoadSceneAsync(escena);

        // Permitir que se inicialice el nivel
        yield return null;

        // Aclarar lentamente la pantalla
        yield return Fundido(1f, 0f);

        grupo.blocksRaycasts = false;

        // Reanudar el juego
        Time.timeScale = 1f;

        enTransicion = false;

        // Eliminar el Canvas temporal
        Destroy(gameObject);
    }

    IEnumerator Fundido(float inicio, float final)
    {
        float tiempo = 0f;
        float tiempoTotal = Mathf.Max(0.01f, duracion);

        grupo.alpha = inicio;

        while (tiempo < tiempoTotal)
        {
            tiempo += Time.unscaledDeltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / tiempoTotal
            );

            grupo.alpha = Mathf.SmoothStep(
                inicio,
                final,
                progreso
            );

            yield return null;
        }

        grupo.alpha = final;
    }
}