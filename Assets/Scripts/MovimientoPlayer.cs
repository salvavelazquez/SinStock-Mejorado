
using System.Collections;
using UnityEngine;

public class MovimientoPlayer : MonoBehaviour
{
    [Header("Control de movimiento")]
    [SerializeField] private bool controlesHabilitados = true;

    [SerializeField] private Transform posicionParent;
    [SerializeField] private Transform[] arrayPosicionesHijos;
    [SerializeField] private Transform posicionActual;
    [SerializeField] private int indexPosicionActual = 1;
    [SerializeField] private float velocidadMovimiento = 8f;

    [Header("Salto")]
    [SerializeField] private float fuerzaSalto = 6f;
    [SerializeField] private bool enSuelo;
    [SerializeField] private LayerMask capaSuelo;
    [SerializeField] private Transform comprobadorSuelo;

    private Rigidbody rb;

    [Header("Animaciones")]
    public Animator animOsito;
    public Animator animGolem;
    public Animator animRosado;

    private Animator anim;

    [Header("Modelos")]
    public GameObject ositoNormal;
    public GameObject golemChocolate;
    public GameObject ositoRosado;

    [Header("Habilidades especiales")]
    [SerializeField] private float duracionGolem = 10f;
    [SerializeField] private float duracionRosado = 10f;
    [SerializeField] private float multiplicadorVelocidadRosado = 1.7f;

    public bool esGrande = false;

    private float velocidadOriginal;
    private Coroutine rutinaHabilidad;

    public float TiempoRestanteHabilidad { get; private set; }
    public bool HabilidadActiva { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        anim = animOsito;

        arrayPosicionesHijos =
            new Transform[posicionParent.childCount];

        for (int i = 0; i < posicionParent.childCount; i++)
        {
            arrayPosicionesHijos[i] =
                posicionParent.GetChild(i);
        }

        indexPosicionActual = Mathf.Clamp(
            indexPosicionActual,
            0,
            arrayPosicionesHijos.Length - 1
        );

        posicionActual =
            arrayPosicionesHijos[indexPosicionActual];

        velocidadOriginal = velocidadMovimiento;
    }

    private void Update()
    {
        // Controles de teclado para PC.
        if (Input.GetKeyDown(KeyCode.A) ||
            Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoverIzquierda();
        }

        if (Input.GetKeyDown(KeyCode.D) ||
            Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoverDerecha();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Salto();
        }

        // Movimiento hacia el carril seleccionado.
        posicionActual =
            arrayPosicionesHijos[indexPosicionActual];

        Vector3 posicionObjetivo = new Vector3(
            posicionActual.position.x,
            transform.position.y,
            posicionActual.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            posicionObjetivo,
            velocidadMovimiento * Time.deltaTime
        );
    }

    public void HabilitarControles(bool habilitar)
    {
        controlesHabilitados = habilitar;
    }

    public void MoverIzquierda()
    {
        if (!controlesHabilitados)
            return;

        if (indexPosicionActual > 0)
        {
            indexPosicionActual--;
        }
    }

    public void MoverDerecha()
    {
        if (!controlesHabilitados)
            return;

        if (indexPosicionActual <
            arrayPosicionesHijos.Length - 1)
        {
            indexPosicionActual++;
        }
    }

    public void Salto()
    {
        if (!controlesHabilitados)
            return;

        enSuelo = Physics.CheckSphere(
            comprobadorSuelo.position,
            0.1f,
            capaSuelo
        );

        if (enSuelo)
        {
            rb.AddForce(
                Vector3.up * fuerzaSalto,
                ForceMode.Impulse
            );

            if (anim != null)
            {
                anim.SetTrigger("isJump");
            }
        }
    }

    // ==============================
    // TRANSFORMACION GOLEM
    // ==============================

    public void TransformarGolem()
    {
        DetenerHabilidadAnterior();

        esGrande = true;
        velocidadMovimiento = velocidadOriginal;

        ositoNormal.SetActive(false);
        golemChocolate.SetActive(true);
        ositoRosado.SetActive(false);

        anim = animGolem;

        rutinaHabilidad = StartCoroutine(
            TemporizadorHabilidad(duracionGolem)
        );

        Debug.Log(
            "Golem activado: resistencia durante " +
            duracionGolem + " segundos"
        );
    }

    // ==============================
    // TRANSFORMACION ROSADA
    // ==============================

    public void TransformarOsitoRosado()
    {
        DetenerHabilidadAnterior();

        esGrande = false;

        velocidadMovimiento =
            velocidadOriginal *
            multiplicadorVelocidadRosado;

        ositoNormal.SetActive(false);
        golemChocolate.SetActive(false);
        ositoRosado.SetActive(true);

        anim = animRosado;

        rutinaHabilidad = StartCoroutine(
            TemporizadorHabilidad(duracionRosado)
        );

        Debug.Log(
            "Rosado activado: agilidad durante " +
            duracionRosado + " segundos"
        );
    }

    // ==============================
    // VOLVER A FULBITO NORMAL
    // ==============================

    public void TransformarOsito()
    {
        DetenerHabilidadAnterior();

        esGrande = false;
        velocidadMovimiento = velocidadOriginal;

        ositoRosado.SetActive(false);
        golemChocolate.SetActive(false);
        ositoNormal.SetActive(true);

        anim = animOsito;

        Debug.Log("Fulbito volvio a su forma normal");
    }

    // ==============================
    // TEMPORIZADOR
    // ==============================

    private IEnumerator TemporizadorHabilidad(
        float duracion)
    {
        HabilidadActiva = true;
        TiempoRestanteHabilidad = duracion;

        while (TiempoRestanteHabilidad > 0f)
        {
            TiempoRestanteHabilidad -= Time.deltaTime;

            yield return null;
        }

        TiempoRestanteHabilidad = 0f;
        rutinaHabilidad = null;

        TransformarOsito();
    }

    private void DetenerHabilidadAnterior()
    {
        if (rutinaHabilidad != null)
        {
            StopCoroutine(rutinaHabilidad);
            rutinaHabilidad = null;
        }

        HabilidadActiva = false;
        TiempoRestanteHabilidad = 0f;
    }
}
