
using UnityEngine;

public class SpawnerAlfajores : MonoBehaviour
{
    [Header("Control del tutorial")]
    [SerializeField] private bool puedeGenerar = true;

    [Header("Alfajores comunes")]
    public GameObject alfajorPrefab;
    public float tiempoSpawn = 1f;
    public Transform[] puntosSpawn;

    [Header("Alfajores especiales")]
    public GameObject[] alfajoresPoderosos;

    public GameObject alfajorBlanco;
    public GameObject alfajorMarron;
    public GameObject alfajorRosado;

    [Header("Configuracion de etapas")]
    [SerializeField] private int comunesParaBlanco = 5;
    [SerializeField] private int comunesParaRosado = 5;
    [SerializeField] private int comunesParaMarron = 5;

    [Header("Tiempo de aparicion especial")]
    public float intervaloEspecial = 5f;

    private float temporizadorEspecial = 0f;

    private bool generacionComunFinalizada = false;

    private void Start()
    {
        if (puedeGenerar)
        {
            IniciarGeneracionComun();
        }
    }

    private void IniciarGeneracionComun()
    {
        CancelInvoke(nameof(GenerarAlfajor));

        if (tiempoSpawn <= 0f)
        {
            Debug.LogWarning(
                "El tiempoSpawn debe ser mayor a cero."
            );
            return;
        }

        InvokeRepeating(
            nameof(GenerarAlfajor),
            1f,
            tiempoSpawn
        );
    }

    private void Update()
    {
        
        if (!puedeGenerar)
            return;

        if (!generacionComunFinalizada &&
          GameManager.instancia.faseActual == 2 &&
         GameManager.instancia.ObtenerAlfajoresEtapa() >= comunesParaMarron)
        {
            generacionComunFinalizada = true;

            CancelInvoke(nameof(GenerarAlfajor));

            Debug.Log(
                "Objetivo final desbloqueado: " +
                "se detuvo la generacion de alfajores comunes."
            );
        }

        if (GameManager.instancia == null)
            return;

        temporizadorEspecial += Time.deltaTime;

        if (temporizadorEspecial >= intervaloEspecial)
        {
            temporizadorEspecial = 0f;
            VerificarEspeciales();
        }
    }

    private void VerificarEspeciales()
    {
        int cantidadEtapa =
            GameManager.instancia.ObtenerAlfajoresEtapa();

        int fase = GameManager.instancia.faseActual;

        // ETAPA 0 - NORTE
        if (fase == 0 &&
            cantidadEtapa >= comunesParaBlanco)
        {
            SpawnearAlfajorBlanco();
        }

        // ETAPA 1 - CENTRO
        else if (fase == 1 &&
                 cantidadEtapa >= comunesParaRosado)
        {
            SpawnearAlfajorRosado();
        }

        // ETAPA 2 - PATAGONIA
        else if (fase == 2 &&
                 cantidadEtapa >= comunesParaMarron)
        {
            SpawnearAlfajorMarron();
        }
    }

    private void GenerarAlfajor()
    {
        if (!puedeGenerar)
            return;

        if (alfajorPrefab == null)
            return;

        if (puntosSpawn == null || puntosSpawn.Length == 0)
            return;

        int indice = Random.Range(0, puntosSpawn.Length);

        if (puntosSpawn[indice] == null)
            return;

        Instantiate(
            alfajorPrefab,
            puntosSpawn[indice].position,
            Quaternion.identity
        );
    }

    public void GenerarAlfajorPoderoso()
    {
        if (!puedeGenerar)
            return;

        // Genera solamente el legendario
        // correspondiente a la etapa actual.
        VerificarEspeciales();
    }

    public void SpawnearAlfajorBlanco()
    {
        SpawnEspecial(alfajorBlanco);
    }

    public void SpawnearAlfajorMarron()
    {
        SpawnEspecial(alfajorMarron);
    }

    public void SpawnearAlfajorRosado()
    {
        SpawnEspecial(alfajorRosado);
    }

    private void SpawnEspecial(GameObject prefab)
    {
        if (!puedeGenerar)
            return;

        if (prefab == null)
            return;

        if (puntosSpawn == null || puntosSpawn.Length == 0)
            return;

        int indice = Random.Range(0, puntosSpawn.Length);

        if (puntosSpawn[indice] == null)
            return;

        Instantiate(
            prefab,
            puntosSpawn[indice].position,
            Quaternion.identity
        );
    }

    public void PausarGeneracion()
    {
        puedeGenerar = false;

        CancelInvoke(nameof(GenerarAlfajor));

        temporizadorEspecial = 0f;
    }

    public void ReanudarGeneracion()
    {
        if (puedeGenerar)
            return;

        puedeGenerar = true;
        temporizadorEspecial = 0f;

        if (!generacionComunFinalizada)
        {
            IniciarGeneracionComun();
        }
    }
}
