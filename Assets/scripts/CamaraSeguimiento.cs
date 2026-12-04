using UnityEngine;

public class CamaraSeguimiento : MonoBehaviour
{
    [Header("Objetivo")]
    public Transform jugador;

    [Header("Configuracion de camara")]
    public float suavizado = 0.2f;

    public Vector3 desplazamiento =
        new Vector3(0f, 1f, -10f);

    private Vector3 velocidad = Vector3.zero;

    void Start()
    {
        // Colocar la camara inmediatamente
        // sobre Lumen al iniciar el nivel
        if (jugador != null)
        {
            transform.position =
                jugador.position + desplazamiento;

            velocidad = Vector3.zero;
        }
    }

    void LateUpdate()
    {
        if (jugador == null || Time.timeScale == 0f)
            return;

        Vector3 posicionObjetivo =
            jugador.position + desplazamiento;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionObjetivo,
            ref velocidad,
            suavizado
        );
    }
}