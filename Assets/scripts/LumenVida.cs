using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class LumenVida : MonoBehaviour
{
    [Header("Sistema de vidas")]
    public int vidasMaximas = 3;

    [SerializeField]
    private int vidasActuales;

    private static int? vidasPendientes;

    [Header("Interfaz de usuario")]
    public TMP_Text textoVidas;

    [Header("Game Over")]
    public GameObject panelGameOver;
    public string escenaInicio = "Inicio";

    [Header("Configuracion de daño")]
    public float tiempoInvulnerabilidad = 1.5f;
    public float velocidadParpadeo = 0.1f;

    private bool invulnerable = false;
    private bool juegoTerminado = false;

    private SpriteRenderer sprite;

    void Awake()
    {
        // Recuperar las vidas del nivel anterior
        vidasActuales = vidasPendientes ?? vidasMaximas;

        // Limpiar los datos de transferencia
        vidasPendientes = null;

        sprite = GetComponent<SpriteRenderer>();

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(false);
        }

        ActualizarInterfaz();
    }
    void Update()
    {
        
        // Reiniciar cuando el juego haya terminado
        if (juegoTerminado &&
            Input.GetKeyDown(KeyCode.R))
        {
            ReiniciarJuego();
        }
    }

    public void RecibirDano(int cantidad)
    {

        if (Time.timeScale == 0f)
            return;
        // Evitar daño repetido o despues de morir
        if (invulnerable || juegoTerminado
            || vidasActuales <= 0)
        {
            return;
        }

        // Restar vidas
        vidasActuales = Mathf.Max(
            0, vidasActuales - cantidad
        );

        ActualizarInterfaz();

        Debug.Log(
            "Vidas restantes: " + vidasActuales
        );

        // Comprobar si Lumen perdio todas sus vidas
        if (vidasActuales <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(Invulnerabilidad());
        }
    }

    void ActualizarInterfaz()
    {
        if (textoVidas != null)
        {
            textoVidas.text = "Lives: " + vidasActuales;
        }
    }

    IEnumerator Invulnerabilidad()
    {
        invulnerable = true;

        float tiempoFinal =
            Time.time + tiempoInvulnerabilidad;

        while (Time.time < tiempoFinal)
        {
            sprite.enabled = !sprite.enabled;

            yield return new WaitForSeconds(
                velocidadParpadeo
            );
        }

        sprite.enabled = true;

        invulnerable = false;
    }

    void Morir()
    {
        juegoTerminado = true;

        StopAllCoroutines();

        sprite.enabled = true;

        // Desactivar los controles de Lumen
        LumenMovimiento movimiento =
            GetComponent<LumenMovimiento>();

        if (movimiento != null)
        {
            movimiento.enabled = false;
        }

        // Mostrar la pantalla de Game Over
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
        }

        Debug.Log("GAME OVER");

        // Detener el juego
        Time.timeScale = 0f;
    }

    void ReiniciarJuego()
    {
        vidasPendientes = null;

        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaInicio);
    }

    public void GuardarVidasParaSiguienteNivel()
    {
        vidasPendientes = vidasActuales;
    }

    public static void ReiniciarProgreso()
    {
        vidasPendientes = null;
    }

}

