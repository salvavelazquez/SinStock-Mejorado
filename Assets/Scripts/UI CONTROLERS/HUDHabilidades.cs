
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDHabilidades : MonoBehaviour
{
    [Header("Imagenes de legendarios")]
    [SerializeField] private Image imagenBlanco;
    [SerializeField] private Image imagenRosado;
    [SerializeField] private Image imagenMarron;

    [Header("Panel de habilidad")]
    [SerializeField] private GameObject panelHabilidad;
    [SerializeField] private TMP_Text textoHabilidad;
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private Image barraTiempo;

    [Header("Referencias")]
    [SerializeField] private MovimientoPlayer player;

    [Header("Configuracion")]
    [SerializeField] private float duracionGolem = 10f;
    [SerializeField] private float duracionRosado = 10f;

    private void Start()
    {
        ActualizarLegendarios();

        if (panelHabilidad != null)
            panelHabilidad.SetActive(false);
    }

    private void Update()
    {
        ActualizarLegendarios();
        ActualizarHabilidad();
    }

    private void ActualizarLegendarios()
    {
        if (GameManager.instancia == null)
            return;

        int fase = GameManager.instancia.faseActual;

        // Fase 0: ninguno.
        // Fase 1: blanco.
        // Fase 2: blanco y rosado.
        // Fase 3: los tres.

        ActualizarImagen(imagenBlanco, fase >= 1);
        ActualizarImagen(imagenRosado, fase >= 2);
        ActualizarImagen(imagenMarron, fase >= 3);
    }

    private void ActualizarImagen(
        Image imagen,
        bool recuperado)
    {
        if (imagen == null)
            return;

        imagen.color = recuperado
            ? Color.white
            : new Color(0.15f, 0.15f, 0.15f, 1f);
    }

    private void ActualizarHabilidad()
    {
        if (player == null || panelHabilidad == null)
            return;

        if (!player.HabilidadActiva)
        {
            if (panelHabilidad.activeSelf)
                panelHabilidad.SetActive(false);

            return;
        }

        if (!panelHabilidad.activeSelf)
            panelHabilidad.SetActive(true);

        float restante = player.TiempoRestanteHabilidad;

        bool esGolem = player.esGrande;

        float duracionMaxima = esGolem
            ? duracionGolem
            : duracionRosado;

        if (textoHabilidad != null)
        {
            textoHabilidad.text = esGolem
                ? "¡ROMPE TODO!"
                : "¡SÉ VELOZZZ!";
        }

        if (textoTiempo != null)
        {
            textoTiempo.text =
            Mathf.CeilToInt(restante) + " s";
        }

        if (barraTiempo != null)
        {
            barraTiempo.fillAmount = Mathf.Clamp01(
                restante / duracionMaxima
            );

            barraTiempo.color = esGolem
                ? new Color(0.65f, 0.40f, 0.20f)
                : new Color(0.95f, 0.40f, 0.65f);
        }
    }
}
