using UnityEngine;
using UnityEngine.SceneManagement;

public class Isla1 : MonoBehaviour
{
    [Header("Animacion flotante")]
    public float altura = 15f;
    public float velocidad = 2f;

    private RectTransform rect;
    private Vector2 posicionInicial;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        posicionInicial = rect.anchoredPosition;
    }

    void Update()
    {
        float movimiento = Mathf.Sin(Time.time * velocidad) * altura;

        rect.anchoredPosition = posicionInicial + new Vector2(0, movimiento);
    }

    public void AbrirNivel()
    {
        SceneManager.LoadScene("Cinematicainicio");
    }
}