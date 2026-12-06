using System.Collections;
using UnityEngine;

public class GeneradorAtaques : MonoBehaviour
{
    [Header("Camara")]
    public Camera camara;

    [Header("Advertencias")]
    public GameObject trianguloAdvertencia;
    public GameObject sombraPeriodico;
    public GameObject lataSpray;

    [Header("Ataques")]
    public GameObject raqueta;
    public GameObject periodico;
    public GameObject nubeVeneno;

    [Header("Tiempos")]
    public float tiempoAdvertencia = 2f;
    public float esperaMinima = 4f;
    public float esperaMaxima = 8f;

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

            int ataque = Random.Range(0, 3);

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

        float y = Random.Range(abajo + 1f, arriba - 1f);

        Vector3 posicion = new Vector3(x, y, 0);

        GameObject advertencia = Instantiate(
            trianguloAdvertencia,
            posicion,
            Quaternion.identity
        );

        yield return new WaitForSeconds(tiempoAdvertencia);

        Destroy(advertencia);

        GameObject ataque = Instantiate(
            raqueta,
            posicion,
            Quaternion.identity
        );

        MovimientoAtaque movimiento =
            ataque.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.direccion = vieneIzquierda
                ? Vector2.right
                : Vector2.left;
        }
    }

    // --------------------------------
    // ATAQUE CON PERIODICO
    // --------------------------------

    IEnumerator AtaquePeriodico()
    {
        float x = Random.Range(
            izquierda + 1f,
            derecha - 1f
        );

        Vector3 posicionSombra = new Vector3(
            x,
            abajo + 0.5f,
            0
        );

        GameObject sombra = Instantiate(
            sombraPeriodico,
            posicionSombra,
            Quaternion.identity
        );

        yield return new WaitForSeconds(tiempoAdvertencia);

        Destroy(sombra);

        Vector3 posicionPeriodico = new Vector3(
            x,
            arriba + margenBorde,
            0
        );

        GameObject ataque = Instantiate(
            periodico,
            posicionPeriodico,
            Quaternion.identity
        );

        MovimientoAtaque movimiento =
            ataque.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.direccion = Vector2.down;
        }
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

        GameObject lata = Instantiate(
            lataSpray,
            posicion,
            Quaternion.identity
        );

        yield return new WaitForSeconds(tiempoAdvertencia);

        Destroy(lata);

        GameObject nube = Instantiate(
            nubeVeneno,
            posicion,
            Quaternion.identity
        );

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


