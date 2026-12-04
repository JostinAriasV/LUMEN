using UnityEngine;

public class PortalNivel : MonoBehaviour
{
    [Header("Escena de destino")]
    public string siguienteEscena = "Level 2";

    [Header("Transicion")]
    public TransicionNivel transicion;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (Time.timeScale == 0f)
            return;

        LumenVida jugador =
            otro.GetComponentInParent<LumenVida>();

        if (jugador == null)
            return;

        if (transicion == null)
        {
            Debug.LogError(
                "Falta asignar CanvasTransicion al portal"
            );

            return;
        }

        transicion.CambiarNivel(
            siguienteEscena,
            jugador
        );
    }
}