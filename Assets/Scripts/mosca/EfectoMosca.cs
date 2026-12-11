using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EfectosMosca : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animator;

    [Header("Duracion de los efectos")]
    public float duracionImpactoPeriodico = 0.5f;
    public float duracionInvertido = 10f;
    public float duracionVeneno = 7f;
    public float duracionElectrocucion = 1.5f;

    [Header("Caida durante quemadura")]
    public float gravedadQuemadura = 2f;
    public float duracionCaida = 2f;

    [Header("Velocidad durante el veneno")]
    public float multiplicadorVeneno = 0.65f;

    [Header("Accion al terminar la electrocucion")]
    public UnityEvent alTerminarElectrocucion;

    public bool ControlesInvertidos { get; private set; }
    public float MultiplicadorVelocidad { get; private set; } = 1f;
    public bool PartidaTerminada { get; private set; }

    private bool recibiendoEfecto = false;
    private int impactosPeriodico = 0;

    private Coroutine efectoActual;

    // PERIODICO

    public void RecibirPeriodico()
    {
        if (PartidaTerminada)
            return;

        impactosPeriodico++;

        // Tercer impacto: aplastamiento inmediato
        if (impactosPeriodico >= 3)
        {
            PartidaTerminada = true;

            if (efectoActual != null)
                StopCoroutine(efectoActual);

            recibiendoEfecto = false;
            ControlesInvertidos = false;
            MultiplicadorVelocidad = 1f;

            animator.SetTrigger("aplastar");

            StartCoroutine(FinAplastamiento());
            return;
        }

        // Evita acumular efectos simultaneos
        if (recibiendoEfecto)
            return;

        efectoActual = StartCoroutine(EfectoPeriodico());
    }

    private IEnumerator EfectoPeriodico()
    {
        recibiendoEfecto = true;

        animator.SetTrigger("impactoPeriodico");

        yield return new WaitForSeconds(duracionImpactoPeriodico);

        ControlesInvertidos = true;

        yield return new WaitForSeconds(duracionInvertido);

        ControlesInvertidos = false;

        animator.SetTrigger("finInvertido");

        recibiendoEfecto = false;
        efectoActual = null;
    }

    private IEnumerator FinAplastamiento()
    {
        yield return new WaitForSeconds(1.5f);

        alTerminarElectrocucion.Invoke();
    }

    // RAQUETA ELECTRICA

    public void RecibirRaqueta()
    {
        if (PartidaTerminada)
            return;

        PartidaTerminada = true;

        if (efectoActual != null)
            StopCoroutine(efectoActual);

        animator.SetTrigger("ataqueRaqueta");
    }

    public void FinalizarElectrocucion()
    {
        alTerminarElectrocucion.Invoke();
    }

    private IEnumerator FinElectrocucion()
    {
        yield return new WaitForSeconds(duracionElectrocucion);

        alTerminarElectrocucion.Invoke();
    }

    public void IniciarCaidaQuemadura()
    {
        StartCoroutine(CaidaQuemadura());
    }

    private IEnumerator CaidaQuemadura()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb == null)
            yield break;

        // Desactivar el control del personaje
        Movimiento movimiento = GetComponent<Movimiento>();

        if (movimiento != null)
            movimiento.enabled = false;

        // Activar gravedad
        rb.gravityScale = gravedadQuemadura;

        yield return new WaitForSeconds(duracionCaida);

        // Restaurar gravedad original
        rb.gravityScale = 0f;
    }

    // VENENO

    public void RecibirVeneno()
    {
        if (recibiendoEfecto || PartidaTerminada)
            return;

        efectoActual = StartCoroutine(EfectoVeneno());
    }

    private IEnumerator EfectoVeneno()
    {
        recibiendoEfecto = true;

        animator.SetTrigger("nubeVeneno");

        MultiplicadorVelocidad = multiplicadorVeneno;

        yield return new WaitForSeconds(duracionVeneno);

        MultiplicadorVelocidad = 1f;

        animator.SetTrigger("finVeneno");

        recibiendoEfecto = false;
        efectoActual = null;
    }
}
