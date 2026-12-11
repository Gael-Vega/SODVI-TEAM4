
using UnityEngine;
using TMPro;

public class PuntajeManager : MonoBehaviour
{
    [Header("Distancia")]
    public float velocidadFondo = 3f;
    private float distanciaRecorrida = 0f;

    [Header("Monedas")]
    private int monedas = 0;

    [Header("Textos de interfaz")]
    public TMP_Text textoDistancia;
    public TMP_Text textoMonedas;

    public float DistanciaRecorrida => distanciaRecorrida;
    public int Monedas => monedas;

    private EfectosMosca mosca;

    private void Start()
    {
        mosca = FindFirstObjectByType<EfectosMosca>();
    }

    private void Update()
    {
        // Calcula el avance mientras la partida está activa.
        if (mosca != null && mosca.PartidaTerminada)
            return;

        distanciaRecorrida += velocidadFondo * Time.deltaTime;

        ActualizarInterfaz();
    }

    public void SumarMoneda()
    {
        monedas++;
        ActualizarInterfaz();
    }

    private void ActualizarInterfaz()
    {
        if (textoDistancia != null)
            textoDistancia.text = Mathf.FloorToInt(distanciaRecorrida) + " m";

        if (textoMonedas != null)
            textoMonedas.text = monedas.ToString();
    }
}
