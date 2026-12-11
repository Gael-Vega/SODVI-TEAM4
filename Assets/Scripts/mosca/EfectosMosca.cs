using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class EfectosMosca : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animator;

    [Header("Duracion de los efectos")]
    public float duracionImpactoPeriodico = 0.30f;
    public float duracionInvertido = 7f;
    public float duracionVeneno = 7f;
    public float duracionMareada = 7f;
    public float duracionElectrocucion = 1.5f;
    [Tooltip("Si el evento de la animacion no llega, el Game Over sale despues de estos segundos.")]
    public float respaldoGameOver = 3.5f;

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

    // Como murio la mosca (para la foto del refri en el Game Over)
    public enum CausaMuerte { Ninguna, Aplastada, Electrocutada }
    public CausaMuerte Causa { get; private set; } = CausaMuerte.Ninguna;
    public int ImpactosPeriodico => impactosPeriodico;

    private bool recibiendoEfecto = false;
    private int impactosPeriodico = 0;

    private Coroutine efectoActual;
    private bool finAvisado = false;

    // Llama al Game Over una sola vez, venga de donde venga
    private void AvisarFin()
    {
        if (finAvisado)
            return;

        finAvisado = true;
        alTerminarElectrocucion.Invoke();
    }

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
            Causa = CausaMuerte.Aplastada;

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

    // Comienza Mareada y se invierten los controles.
    ControlesInvertidos = true;

    yield return new WaitForSeconds(duracionMareada);

    // Termina Mareada y se restauran los controles.
    ControlesInvertidos = false;

    animator.SetTrigger("finInvertido");

    recibiendoEfecto = false;
    efectoActual = null;
}

    private IEnumerator FinAplastamiento()
    {
        yield return new WaitForSeconds(1.5f);

        AvisarFin();
    }

    // RAQUETA ELECTRICA

    public void RecibirRaqueta()
    {
        if (PartidaTerminada)
            return;

        PartidaTerminada = true;
        Causa = CausaMuerte.Electrocutada;

        if (efectoActual != null)
            StopCoroutine(efectoActual);

        recibiendoEfecto = false;
        ControlesInvertidos = false;
        MultiplicadorVelocidad = 1f;

        animator.SetTrigger("ataqueRaqueta");

        // Respaldo: si el evento FinalizarElectrocucion de la animacion
        // no se ejecuta, el Game Over sale de todos modos.
        StartCoroutine(FinElectrocucion());
    }

    public void FinalizarElectrocucion()
    {
        AvisarFin();
    }

    private IEnumerator FinElectrocucion()
    {
        yield return new WaitForSeconds(respaldoGameOver);

        AvisarFin();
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

        // Desactivar los límites de la cámara
        BorderManager border = GetComponent<BorderManager>();

        if (border != null)
                border.enabled = false;    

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