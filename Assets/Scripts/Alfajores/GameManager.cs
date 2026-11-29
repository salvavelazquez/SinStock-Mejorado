
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Interfaz")]
    public TextMeshProUGUI textoAlfajores;

    [Header("Progreso del juego")]
    public int faseActual = 0;

    [SerializeField] private int cantidadAlfajores = 0;
    [SerializeField] private int alfajoresEtapa = 0;

    public SpawnerAlfajores spawner;
    public static int puntajeFinal;

    [Header("Alfajores legendarios")]
    [SerializeField] private bool blancoRecuperado = false;
    [SerializeField] private bool marronRecuperado = false;
    [SerializeField] private bool rosadoRecuperado = false;

    private bool partidaTerminada = false;

    private void Awake()
    {
        instancia = this;
    }

    // Suma alfajores comunes al total y a la etapa actual.
    public void SumarAlfajor()
    {
        if (partidaTerminada)
            return;

        cantidadAlfajores++;
        alfajoresEtapa++;

        if (textoAlfajores != null)
        {
            textoAlfajores.text = cantidadAlfajores.ToString();
        }
    }

    // Cantidad total de alfajores comunes.
    public int ObtenerCantidadAlfajores()
    {
        return cantidadAlfajores;
    }

    // Cantidad de alfajores comunes de la etapa actual.
    public int ObtenerAlfajoresEtapa()
    {
        return alfajoresEtapa;
    }

    // Registra la recuperación de un alfajor legendario.
    public void RegistrarLegendario(string tipo)
    {
        if (partidaTerminada)
            return;

        switch (tipo)
        {
            case "Blanco":
                if (blancoRecuperado)
                    return;

                blancoRecuperado = true;
                faseActual = 1;
                break;

            case "Rosado":
                if (rosadoRecuperado)
                    return;

                rosadoRecuperado = true;
                faseActual = 2;
                break;

            case "Marron":
                if (marronRecuperado)
                    return;

                marronRecuperado = true;
                faseActual = 3;
                break;

            default:
                Debug.LogWarning(
                    "Legendario desconocido: " + tipo
                );
                return;
        }

        // Reinicia solamente el contador de la etapa.
        alfajoresEtapa = 0;

        Debug.Log(
            "Legendario recuperado: " + tipo
        );

        Debug.Log(
            "Total de alfajores comunes: " +
            cantidadAlfajores
        );

        Debug.Log(
            "Nueva etapa: " + faseActual
        );

        VerificarVictoria();
    }

    // Devuelve cuántos legendarios se recuperaron.
    public int ObtenerLegendariosRecuperados()
    {
        int total = 0;

        if (blancoRecuperado)
            total++;

        if (rosadoRecuperado)
            total++;

        if (marronRecuperado)
            total++;

        return total;
    }

    // Comprueba si Fulbito recuperó los tres legendarios.
    private void VerificarVictoria()
    {
        if (blancoRecuperado &&
            rosadoRecuperado &&
            marronRecuperado)
        {
            GanarPartida();
        }
    }

    public void GanarPartida()
    {
        if (partidaTerminada)
            return;

        partidaTerminada = true;

        puntajeFinal = cantidadAlfajores;

        Debug.Log(
            "¡Victoria! Se recuperaron los 3 legendarios."
        );

        SceneManager.LoadScene(3);
    }

    public void PerderPartida()
    {
        if (partidaTerminada)
            return;

        partidaTerminada = true;

        puntajeFinal = cantidadAlfajores;

        SceneManager.LoadScene(4);
    }
}
