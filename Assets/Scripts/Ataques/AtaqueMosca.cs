using System.Collections;
using UnityEngine;

public class AtaqueMosca : MonoBehaviour
{
    public enum TipoAtaque { Periodico, Raqueta, Veneno }

    [Header("Tipo de ataque")]
    public TipoAtaque tipoAtaque;

    [Header("Configuracion")]
    public bool destruirAlImpactar = true;

    [Header("Ventana de daño")]
    public bool usarVentanaDanio = false;
    public float inicioDanio = 0.25f;
    public float finDanio = 0.92f;

    private bool yaImpacto = false;
    private Collider2D colisionador;

    private void Start()
    {
        if (usarVentanaDanio)
        {
            colisionador = GetComponent<Collider2D>();

            if (colisionador != null)
            {
                colisionador.enabled = false;
                StartCoroutine(VentanaDanio());
            }
        }
    }

    private IEnumerator VentanaDanio()
    {
        yield return new WaitForSeconds(inicioDanio);

        colisionador.enabled = true;

        yield return new WaitForSeconds(finDanio - inicioDanio);

        colisionador.enabled = false;
    }

    // Si la mosca ya estaba dentro cuando se encendio la colision,
    // tambien cuenta como golpe.
    private void OnTriggerStay2D(Collider2D other)
    {
        OnTriggerEnter2D(other);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        EfectosMosca efectos = other.GetComponent<EfectosMosca>();

        if (efectos == null)
            efectos = other.GetComponentInParent<EfectosMosca>();

        if (efectos == null || yaImpacto)
            return;

        yaImpacto = true;

        switch (tipoAtaque)
        {
            case TipoAtaque.Periodico:
                efectos.RecibirPeriodico();
                break;

            case TipoAtaque.Raqueta:
                if (AudioManager.Instance != null)
                    AudioManager.Instance.ReproducirRaqueta();
                efectos.RecibirRaqueta();
                break;

            case TipoAtaque.Veneno:
                efectos.RecibirVeneno();
                break;
        }

        if (destruirAlImpactar)
            Destroy(gameObject);
    }
}