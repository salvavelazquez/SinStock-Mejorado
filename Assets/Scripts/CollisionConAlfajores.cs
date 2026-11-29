
using UnityEngine;

public class CollisionConAlfajores : MonoBehaviour
{
    [Header("Paisaje Centro - Alfajor Blanco")]
    public Material sueloRocoso2;
    public Material paredesMarron;

    [Header("Paisaje Patagonia - Alfajor Rosado")]
    public Material sueloRosado;
    public Material paredesRosadas;

    [Header("Referencias")]
    public IntroCamara introCamara;
    public SueloEndlessRuner cambioDeMapa;
    public MovimientoPlayer player;

    private void OnTriggerEnter(Collider other)
    {
        GameManager gm = GameManager.instancia;

        if (gm == null)
            return;

        // ETAPA 0: NORTE -> CENTRO
        if (other.CompareTag("AlfajorBlanco"))
        {
            if (gm.faseActual != 0)
            {
                Destroy(other.gameObject);
                return;
            }

            gm.RegistrarLegendario("Blanco");

            cambioDeMapa.CambiarMaterial(
                sueloRocoso2,
                paredesMarron
            );

            player.TransformarGolem();

            /*if (introCamara != null)
                introCamara.MostrarGolem();*/

            Debug.Log(
                "Legendario BLANCO: Centro y Golem"
            );

            Destroy(other.gameObject);
        }

        // ETAPA 1: CENTRO -> PATAGONIA
        else if (other.CompareTag("AlfajorRosado"))
        {
            if (gm.faseActual != 1)
            {
                Destroy(other.gameObject);
                return;
            }

            gm.RegistrarLegendario("Rosado");

            cambioDeMapa.CambiarMaterial(
                sueloRosado,
                paredesRosadas
            );

            player.TransformarOsitoRosado();

            Debug.Log(
                "Legendario ROSADO: Patagonia"
            );

            Destroy(other.gameObject);
        }

        // ETAPA 2: PATAGONIA -> VICTORIA
        else if (other.CompareTag("AlfajorMarron"))
        {
            if (gm.faseActual != 2)
            {
                Destroy(other.gameObject);
                return;
            }

            // El GameManager registra el tercer
            // legendario y carga la escena Victoria.
            gm.RegistrarLegendario("Marron");

            Debug.Log(
                "Legendario MARRON: Mision completada"
            );

            Destroy(other.gameObject);
        }
    }
}
