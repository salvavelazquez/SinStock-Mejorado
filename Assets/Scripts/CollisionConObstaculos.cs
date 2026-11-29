
using System.Collections;
using UnityEngine;

public class CollisionConObstaculos : MonoBehaviour
{
    [Header("Efectos de derrota")]
    public ParticleSystem collisionEffect01;
    public ParticleSystem collisionEffect02;
    public ParticleSystem collisionEffect03;

    [Header("Audio")]
    public AudioClip choque;

    [Header("Efecto Golem")]
    [SerializeField] private ParticleSystem efectoRomper;
    [SerializeField] private AudioClip sonidoRomper;

    private MovimientoPlayer playerChocolate;
    private bool muriendo = false;

    private void Awake()
    {
        playerChocolate = GetComponent<MovimientoPlayer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Obstaculo"))
            return;

        if (playerChocolate == null || muriendo)
            return;

        // GOLEM: destruye el obstaculo.
        if (playerChocolate.esGrande)
        {
            RomperObstaculo(other);
            return;
        }

        // FULBITO NORMAL O ROSADO: pierde.
        muriendo = true;

        Debug.Log("Colision con obstaculo");

        if (collisionEffect01 != null)
            collisionEffect01.Play();

        if (collisionEffect02 != null)
            collisionEffect02.Play();

        if (collisionEffect03 != null)
            collisionEffect03.Play();

        if (choque != null)
        {
            AudioSource.PlayClipAtPoint(
                choque,
                transform.position
            );
        }

        StartCoroutine(EsperarYMorir());
    }

    private void RomperObstaculo(Collider obstaculo)
    {
        Debug.Log("Golem destruyo un obstaculo");

        // Evita volver a detectar el mismo obstaculo.
        obstaculo.enabled = false;

        // Efecto visual.
        if (efectoRomper != null)
        {
            ParticleSystem efecto = Instantiate(
                efectoRomper,
                obstaculo.bounds.center,
                Quaternion.identity
            );

            efecto.Play();

            Destroy(efecto.gameObject, 3f);
        }

        // Efecto de sonido.
        if (sonidoRomper != null)
        {
            AudioSource.PlayClipAtPoint(
                sonidoRomper,
                obstaculo.transform.position
            );
        }

        // Destruye el objeto del obstaculo.
        Destroy(obstaculo.gameObject);
    }

    private IEnumerator EsperarYMorir()
    {
        yield return new WaitForSeconds(0.6f);

        if (GameManager.instancia != null)
            GameManager.instancia.PerderPartida();
    }
}
