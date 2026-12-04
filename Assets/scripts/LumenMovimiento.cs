using UnityEngine;

public class LumenMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float fuerzaSalto = 12f;

    [Header("Detector de suelo")]
    public LayerMask capaSuelo;

    [SerializeField]
    private bool enSuelo;

    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator animator;

    private float movimiento;
    private bool solicitarSalto;

    private string animacionActual = "";

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {

        if (Time.timeScale == 0f)
        {
            movimiento = 0f;
            solicitarSalto = false;
            return;
        }

        // Movimiento horizontal
        movimiento = Input.GetAxisRaw("Horizontal");

        // Orientacion del personaje
        if (movimiento > 0)
        {
            sprite.flipX = false;
        }
        else if (movimiento < 0)
        {
            sprite.flipX = true;
        }

        // Detectar salto
        if (Input.GetKeyDown(KeyCode.Space))
        {
            solicitarSalto = true;
        }
    }

    void FixedUpdate()
    {
        // Detectar suelo sin confundirlo con paredes
        ContactFilter2D filtro = new ContactFilter2D();

        filtro.SetLayerMask(capaSuelo);
        filtro.SetNormalAngle(45f, 135f);
        filtro.useTriggers = false;

        enSuelo = rb.IsTouching(filtro)
                  && rb.linearVelocity.y <= 0.1f;

        // Movimiento horizontal
        rb.linearVelocity = new Vector2(
            movimiento * velocidad,
            rb.linearVelocity.y
        );

        // Ejecutar salto
        if (solicitarSalto && enSuelo)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );

            enSuelo = false;
        }

        solicitarSalto = false;

        ActualizarAnimacion();
    }

    void ActualizarAnimacion()
    {
        if (!enSuelo)
        {
            CambiarAnimacion("Jump");
        }
        else if (Mathf.Abs(movimiento) > 0.01f)
        {
            CambiarAnimacion("Run");
        }
        else
        {
            CambiarAnimacion("Idle");
        }
    }

    void CambiarAnimacion(string nuevaAnimacion)
    {
        if (animacionActual == nuevaAnimacion)
            return;

        animator.Play(nuevaAnimacion, 0, 0f);

        animacionActual = nuevaAnimacion;
    }
}