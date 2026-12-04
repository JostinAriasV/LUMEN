using UnityEngine;

public class AbejaMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 20f;
    public float distancia = 28f;

    [Header("Orientacion")]
    public bool spriteMiraDerecha = true;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;

    private Vector2 posicionInicial;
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
        // Calcular el extremo de la patrulla
        float limite = posicionInicial.x
                     + distancia * direccion;

        Vector2 objetivo = new Vector2(
            limite,
            posicionInicial.y
        );

        // Mover la abeja suavemente
        Vector2 nuevaPosicion = Vector2.MoveTowards(
            rb.position,
            objetivo,
            velocidad * Time.fixedDeltaTime
        );

        rb.MovePosition(nuevaPosicion);

        // Cambiar la orientacion
        sprite.flipX = spriteMiraDerecha
            ? direccion < 0
            : direccion > 0;

        // Cambiar de direccion al llegar al limite
        if (Vector2.Distance(nuevaPosicion, objetivo) < 0.001f)
        {
            direccion *= -1;
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector3 centro = Application.isPlaying
            ? (Vector3)posicionInicial
            : transform.position;

        Vector3 izquierda = centro
            - Vector3.right * distancia;

        Vector3 derecha = centro
            + Vector3.right * distancia;

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(izquierda, derecha);
        Gizmos.DrawWireSphere(izquierda, 0.1f);
        Gizmos.DrawWireSphere(derecha, 0.1f);
    }
}