using UnityEngine;

public class MurcielagoMovimiento : MonoBehaviour
{
    [Header("Movimiento horizontal")]
    public float velocidad = 3f;
    public float distancia = 4f;

    [Header("Movimiento vertical")]
    public float amplitud = 0.5f;
    public float frecuencia = 2f;

    [Header("Orientacion")]
    public bool spriteMiraDerecha = true;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    private Vector2 posicionInicial;
    private float desplazamientoX;
    private float tiempo;
    private int direccion = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        posicionInicial = rb.position;
    }

    void FixedUpdate()
    {
        // Actualizar el tiempo
        tiempo += Time.fixedDeltaTime;

        // Calcular movimiento horizontal
        desplazamientoX = Mathf.MoveTowards(
            desplazamientoX,
            distancia * direccion,
            velocidad * Time.fixedDeltaTime
        );

        float posicionX =
            posicionInicial.x + desplazamientoX;

        // Calcular movimiento ondulatorio
        float posicionY = posicionInicial.y
            + Mathf.Sin(tiempo * frecuencia)
            * amplitud;

        // Aplicar movimiento
        rb.MovePosition(
            new Vector2(posicionX, posicionY)
        );

        // Orientar el murcielago
        sprite.flipX = spriteMiraDerecha
            ? direccion < 0
            : direccion > 0;

        // Cambiar direccion al llegar al limite
        if (Mathf.Abs(
            desplazamientoX - distancia * direccion
        ) < 0.001f)
        {
            direccion *= -1;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 centro = Application.isPlaying
            ? (Vector3)posicionInicial
            : transform.position;

        Gizmos.color = Color.yellow;

        Vector3 izquierda =
            centro - Vector3.right * distancia;

        Vector3 derecha =
            centro + Vector3.right * distancia;

        Gizmos.DrawLine(izquierda, derecha);

        Gizmos.DrawWireSphere(izquierda, 0.1f);
        Gizmos.DrawWireSphere(derecha, 0.1f);

        // Mostrar la zona de vuelo
        Gizmos.DrawWireCube(
            centro,
            new Vector3(
                distancia * 2f,
                amplitud * 2f,
                0f
            )
        );
    }
}