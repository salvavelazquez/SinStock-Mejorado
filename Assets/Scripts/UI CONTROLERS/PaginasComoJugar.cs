
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PaginasComoJugar : MonoBehaviour
{
    [Header("Paginas")]
    [SerializeField] private GameObject paginaHistoria;
    [SerializeField] private GameObject paginaControles;

    [Header("Navegacion")]
    [SerializeField] private Button botonAnterior;
    [SerializeField] private Button botonSiguiente;
    [SerializeField] private TMP_Text textoPagina;

    [Header("Configuracion por plataforma")]
    [SerializeField] private GameObject botonPracticarControles;

    private int paginaActual = 0;

    private void OnEnable()
    {
        paginaActual = 0;

        if (botonPracticarControles != null)
        {
            botonPracticarControles.SetActive(
                Application.isMobilePlatform
            );
        }

        ActualizarPagina();
    }

    public void Siguiente()
    {
        paginaActual = Mathf.Min(paginaActual + 1, 1);
        ActualizarPagina();
    }

    public void Anterior()
    {
        paginaActual = Mathf.Max(paginaActual - 1, 0);
        ActualizarPagina();
    }

    private void ActualizarPagina()
    {
        if (paginaHistoria != null)
            paginaHistoria.SetActive(paginaActual == 0);

        if (paginaControles != null)
            paginaControles.SetActive(paginaActual == 1);

        if (botonAnterior != null)
            botonAnterior.gameObject.SetActive(paginaActual > 0);

        if (botonSiguiente != null)
            botonSiguiente.gameObject.SetActive(paginaActual < 1);

        if (textoPagina != null)
            textoPagina.text = (paginaActual + 1) + " / 2";
    }
}
