using UnityEngine;

public class ObjetoDano : MonoBehaviour
{
    [Header("Daño del objeto")]
    public int cantidadDano = 1;

    void OnTriggerEnter2D(Collider2D otro)
    {
        AplicarDano(otro);
    }

    void OnTriggerStay2D(Collider2D otro)
    {
        AplicarDano(otro);
    }

    void AplicarDano(Collider2D otro)
    {
        LumenVida vida =
            otro.GetComponentInParent<LumenVida>();

        if (vida != null)
        {
            vida.RecibirDano(cantidadDano);
        }
    }
}