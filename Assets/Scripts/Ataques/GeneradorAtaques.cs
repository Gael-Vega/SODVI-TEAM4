using System.Collections;
using UnityEngine;

public class GeneradorAtaques : MonoBehaviour
{
    [Header("Camara")]
    public Camera camara;

    [Header("Advertencias")]
    public GameObject trianguloAdvertencia;
    //public GameObject sombraPeriodico;
    public GameObject lataSprayIzquierda;
    public GameObject lataSprayDerecha;

    [Header("Ataques")]
    public GameObject raqueta;
    [Tooltip("Que tan grande se ve la raqueta (1 = tamaño del prefab).")]
    public float escalaRaqueta = 1.8f;
    [Tooltip("Velocidad de la raqueta (el prefab tiene 5).")]
    public float velocidadRaqueta = 3.5f;
    [Tooltip("Que tan rapido gira hacia la mosca. Bajo = movimiento suave.")]
    public float giroRaqueta = 1.5f;
    [Tooltip("Segundos que persigue a la mosca antes de dar el golpe.")]
    public float persecucionRaqueta = 1.6f;
    [Tooltip("Segundos que dura la raqueta (la animacion completa dura 2.25).")]
    public float duracionRaqueta = 2.3f;
    public GameObject periodico;
    public GameObject nubeVenenoIzquierda;
    public GameObject nubeVenenoDerecha;

    [Header("Personaje")]
    public Transform personaje;

    [Header("Spray")]
    [Tooltip("Desactivado: el spray lo hace la Lata Raid que esta siempre en pantalla.")]
    public bool incluirSpray = false;

    [Header("Tiempos")]
    public float tiempoAdvertencia = 1f;
    public float esperaMinima = 0.8f;
    public float esperaMaxima = 1.5f;

    [Header("Altura de los ataques")]
    public float margenBorde = 0.5f;

    private float izquierda;
    private float derecha;
    private float arriba;
    private float abajo;

    void Start()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }

        CalcularLimites();

        StartCoroutine(SecuenciaAtaques());
    }

    void CalcularLimites()
    {
        Vector3 inferiorIzquierdo =
            camara.ViewportToWorldPoint(new Vector3(0, 0, 10));

        Vector3 superiorDerecho =
            camara.ViewportToWorldPoint(new Vector3(1, 1, 10));

        izquierda = inferiorIzquierdo.x;
        derecha = superiorDerecho.x;
        abajo = inferiorIzquierdo.y;
        arriba = superiorDerecho.y;
    }

    IEnumerator SecuenciaAtaques()
    {
        while (true)
        {
            float espera = Random.Range(
                esperaMinima,
                esperaMaxima
            );

            yield return new WaitForSeconds(espera);

            // 0 = raqueta, 1 = periodico, 2 = spray (solo si incluirSpray esta activado)
            int ataque = Random.Range(0, incluirSpray ? 3 : 2);

            if (ataque == 0)
            {
                yield return StartCoroutine(AtaqueRaqueta());
            }
            else if (ataque == 1)
            {
                yield return StartCoroutine(AtaquePeriodico());
            }
            else
            {
                yield return StartCoroutine(AtaqueSpray());
            }
        }
    }

    // --------------------------------
    // ATAQUE CON RAQUETA
    // --------------------------------

    IEnumerator AtaqueRaqueta()
    {
        bool vieneIzquierda = Random.value < 0.5f;

        float x = vieneIzquierda
            ? izquierda + margenBorde
            : derecha - margenBorde;

        // Sale a la altura de la mosca, no en un lugar al azar
        Vector3 posicion = new Vector3(x, AlturaMosca(), 0);

        GameObject advertencia = Instantiate(
            trianguloAdvertencia,
            posicion,
            Quaternion.identity
        );

        // La advertencia sigue la altura de la mosca mientras avisa
        float t = 0f;
        while (t < tiempoAdvertencia)
        {
            t += Time.deltaTime;
            posicion.y = AlturaMosca();
            if (advertencia != null)
                advertencia.transform.position = posicion;
            yield return null;
        }

        Destroy(advertencia);

        Vector2 direccion = (
            (Vector2)personaje.position - (Vector2)posicion
        ).normalized;

        GameObject ataque = Instantiate(
            raqueta,
            posicion,
            Quaternion.identity
        );

        ataque.transform.localScale *= escalaRaqueta;

        MovimientoAtaque movimiento =
            ataque.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.direccion = direccion;
            movimiento.objetivo = personaje;
            movimiento.seguirObjetivo = true;
            movimiento.velocidad = velocidadRaqueta;
            movimiento.velocidadGiro = giroRaqueta;
            movimiento.tiempoSeguimiento = persecucionRaqueta;
        }

        // Se quita al terminar la animacion para que no quede invisible pegando
        Destroy(ataque, duracionRaqueta);
    }

    float AlturaMosca()
    {
        return Mathf.Clamp(
            personaje.position.y,
            abajo + 1f,
            arriba - 1f
        );
    }

    // --------------------------------
    // ATAQUE CON PERIODICO
    // --------------------------------

    IEnumerator AtaquePeriodico()
    {
        yield return new WaitForSeconds(tiempoAdvertencia);

        // Obtener la posición actual del personaje
        float x = personaje.position.x;
        float y = (arriba + abajo) / 2f;

        Vector3 posicionPeriodico = new Vector3(x, y, 0);

        GameObject ataque = Instantiate(
            periodico,
            posicionPeriodico,
            Quaternion.identity
        );

        // Desactivar desplazamiento
        MovimientoAtaque movimiento =
            ataque.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.desplazarse = false;
        }

        // Ajustar el tamaño a la pantalla
        SpriteRenderer sprite =
        ataque.GetComponent<SpriteRenderer>();

        if (sprite != null && sprite.sprite != null)
        {
            float alturaCamara = arriba - abajo;
            float alturaDeseada = alturaCamara * 0.75f;

            float alturaOriginal = sprite.bounds.size.y;

            if (alturaOriginal > 0.001f)
            {
                float escala = alturaDeseada / alturaOriginal;

                ataque.transform.localScale *= escala;
            }
            else
            {
                Debug.LogError("El sprite del periódico tiene altura 0.");
            }
        }
        else
        {
            Debug.LogError("El periódico no tiene SpriteRenderer o no tiene un sprite asignado.");
        }

            // Esperar a que termine la animación
            yield return new WaitForSeconds(2.33f);

            Destroy(ataque);
        }

    // --------------------------------
    // ATAQUE CON SPRAY
    // --------------------------------

    IEnumerator AtaqueSpray()
    {
        bool vieneIzquierda = Random.value < 0.5f;

        float x = vieneIzquierda
            ? izquierda + margenBorde
            : derecha - margenBorde;

        float y = Random.Range(abajo + 1f, arriba - 1f);

        Vector3 posicion = new Vector3(x, y, 0);

        // Seleccionar los objetos según el lado de aparición
        GameObject lataSeleccionada = vieneIzquierda
            ? lataSprayIzquierda
            : lataSprayDerecha;

        GameObject nubeSeleccionada = vieneIzquierda
            ? nubeVenenoIzquierda
            : nubeVenenoDerecha;

        // Crear la lata correspondiente
        GameObject lata = Instantiate(
            lataSeleccionada,
            posicion,
            Quaternion.identity
        );

        yield return new WaitForSeconds(tiempoAdvertencia);

        Destroy(lata);

        // Crear la nube correspondiente
        GameObject nube = Instantiate(
            nubeSeleccionada,
            posicion,
            Quaternion.identity
        );

        // Configurar la dirección del movimiento
        MovimientoAtaque movimiento =
            nube.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.direccion = vieneIzquierda
                ? Vector2.right
                : Vector2.left;
        }
    }
}