using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Muestra las vidas de la mosca con corazones.
// - Cada golpe de periodico quita una vida (al tercero la aplasta).
// - Si la raqueta la electrocuta, se pierden todas.
// Va en el prefab "Vidas": solo hay que arrastrarlo a la escena Juego.
public class SistemaVidas : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Si se deja vacio, busca la mosca solo.")]
    public EfectosMosca mosca;
    [Tooltip("Los corazones de izquierda a derecha.")]
    public Image[] corazones;

    [Header("Sprites")]
    public Sprite vidaLlena;
    public Sprite vidaVacia;
    public Sprite vidaGolpe;

    [Header("Efecto al perder una vida")]
    public int parpadeos = 3;
    public float tiempoParpadeo = 0.08f;
    public float escalaGolpe = 1.35f;

    private int vidasMostradas;

    void Start()
    {
        if (mosca == null)
            mosca = FindFirstObjectByType<EfectosMosca>();

        vidasMostradas = corazones.Length;
        Pintar(vidasMostradas);
    }

    void Update()
    {
        int vidas = VidasActuales();

        if (vidas < vidasMostradas)
        {
            // Animar cada corazon que se perdio (de derecha a izquierda)
            for (int i = vidasMostradas - 1; i >= vidas; i--)
                StartCoroutine(PerderCorazon(i));

            vidasMostradas = vidas;
        }
    }

    int VidasActuales()
    {
        if (mosca == null)
            return corazones.Length;

        if (mosca.PartidaTerminada)
            return 0;

        return Mathf.Clamp(corazones.Length - mosca.ImpactosPeriodico, 0, corazones.Length);
    }

    void Pintar(int vidas)
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
                corazones[i].sprite = i < vidas ? vidaLlena : vidaVacia;
        }
    }

    IEnumerator PerderCorazon(int i)
    {
        Image corazon = corazones[i];
        if (corazon == null)
            yield break;

        Transform t = corazon.transform;
        Vector3 escalaNormal = t.localScale;

        // Tiempo real: tambien se anima aunque el juego este en pausa o en Game Over
        for (int p = 0; p < parpadeos; p++)
        {
            corazon.sprite = vidaGolpe;
            t.localScale = escalaNormal * escalaGolpe;
            yield return new WaitForSecondsRealtime(tiempoParpadeo);

            corazon.sprite = vidaLlena;
            t.localScale = escalaNormal;
            yield return new WaitForSecondsRealtime(tiempoParpadeo);
        }

        corazon.sprite = vidaVacia;
        t.localScale = escalaNormal;
    }
}
