using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
#endif

// Arma la cinematica inicial con los sprites de Assets/Sprites/Menu:
// - "fondo animacion inicial"  -> canasta de fruta (fondo, en loop)
// - "cinematicaInicial"        -> la mosca (tags: Mosca Manos, CAMINANDO, escapando)
// - "animacion hombre inicial" -> la sombra del hombre que llega y da el golpe con la chancla
// Al terminar (o al presionar Espacio / Enter / Esc / Start) carga la escena del juego.
public class CinematicaInicial : MonoBehaviour
{
    [Header("Objetos de la escena")]
    public SpriteRenderer fondo;
    public SpriteRenderer mosca;
    public SpriteRenderer hombre;

    [Header("Cuadros (se llenan solos en el editor)")]
    public Sprite[] cuadrosFondo;
    public Sprite[] cuadrosMosca;
    public Sprite[] cuadrosHombre;

    [Header("Velocidad de cada animacion (segundos por cuadro)")]
    public float duracionCuadroFondo = 0.1f;
    public float duracionCuadroHombre = 0.1f;
    public float duracionManos = 0.11f;      // cuadros 1-4 de la mosca
    public float duracionMoscaResto = 0.15f; // cuadros 5-16 de la mosca

    [Header("Guion (segundos)")]
    [Tooltip("Cuanto tiempo se frota las manos al inicio.")]
    public float tiempoManos = 1.5f;
    [Tooltip("Cuanto tiempo camina sobre la fruta.")]
    public float tiempoCaminando = 1.2f;
    [Tooltip("Cuanto se mueve a la derecha mientras camina (unidades).")]
    public float distanciaCaminando = 0.35f;
    [Tooltip("Cuadro del hombre en el que la mosca se da cuenta y escapa (empieza en 0).")]
    public int cuadroHombreSusto = 12;
    [Tooltip("Velocidad con la que la mosca sale volando de la pantalla.")]
    public float velocidadHuida = 6f;
    [Tooltip("Tiempo que se queda el ultimo cuadro del golpe antes de pasar al juego.")]
    public float esperaFinal = 1.2f;

    [Header("Al terminar")]
    public string escenaSiguiente = "Juego";
    public bool sePuedeSaltar = true;

    private bool terminando = false;

    // Tags de "cinematicaInicial" (cuadros empiezan en 0)
    const int MANOS_INI = 0, MANOS_FIN = 3;
    const int CAMINA_INI = 4, CAMINA_FIN = 7;
    const int ESCAPA_INI = 8, ESCAPA_FIN = 15;

    void Start()
    {
        Time.timeScale = 1f;

        if (hombre != null)
            hombre.enabled = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirCinematica();

        StartCoroutine(AnimarFondo());
        StartCoroutine(Guion());
    }

    void Update()
    {
        if (!sePuedeSaltar || terminando)
            return;

        bool saltar =
            (Keyboard.current != null &&
             (Keyboard.current.spaceKey.wasPressedThisFrame ||
              Keyboard.current.enterKey.wasPressedThisFrame ||
              Keyboard.current.escapeKey.wasPressedThisFrame)) ||
            (Gamepad.current != null &&
             (Gamepad.current.startButton.wasPressedThisFrame ||
              Gamepad.current.buttonSouth.wasPressedThisFrame));

        if (saltar)
            Terminar();
    }

    IEnumerator AnimarFondo()
    {
        if (fondo == null || cuadrosFondo == null || cuadrosFondo.Length == 0)
            yield break;

        int i = 0;
        while (true)
        {
            fondo.sprite = cuadrosFondo[i];
            i = (i + 1) % cuadrosFondo.Length;
            yield return new WaitForSeconds(duracionCuadroFondo);
        }
    }

    float DuracionMosca(int cuadro)
    {
        return cuadro <= MANOS_FIN ? duracionManos : duracionMoscaResto;
    }

    void PonerMosca(int cuadro)
    {
        if (mosca != null && cuadrosMosca != null && cuadro < cuadrosMosca.Length)
            mosca.sprite = cuadrosMosca[cuadro];
    }

    // Repite un rango de cuadros de la mosca durante "segundos"
    IEnumerator LoopMosca(int ini, int fin, float segundos, Vector3 avance)
    {
        float t = 0f;
        int cuadro = ini;
        Vector3 inicio = mosca != null ? mosca.transform.position : Vector3.zero;

        while (t < segundos)
        {
            PonerMosca(cuadro);
            float d = DuracionMosca(cuadro);
            float paso = 0f;
            while (paso < d && t < segundos)
            {
                paso += Time.deltaTime;
                t += Time.deltaTime;
                if (mosca != null)
                    mosca.transform.position = inicio + avance * Mathf.Clamp01(t / segundos);
                yield return null;
            }
            cuadro = cuadro >= fin ? ini : cuadro + 1;
        }
    }

    IEnumerator Guion()
    {
        // 1) La mosca se frota las manos sobre la fruta
        yield return LoopMosca(MANOS_INI, MANOS_FIN, tiempoManos, Vector3.zero);

        // 2) Camina un poco sobre la fruta; mientras, llega la sombra del hombre
        Coroutine animHombre = StartCoroutine(AnimarHombre());
        yield return LoopMosca(CAMINA_INI, CAMINA_FIN, tiempoCaminando, Vector3.right * distanciaCaminando);

        // 3) Sigue frotandose las manos hasta que el hombre levanta la chancla
        while (cuadroHombreActual < cuadroHombreSusto && !hombreTermino)
            yield return LoopMosca(MANOS_INI, MANOS_FIN, DuracionMosca(0) * 4, Vector3.zero);

        // 4) Se da cuenta (!) y escapa
        for (int c = ESCAPA_INI; c <= ESCAPA_FIN; c++)
        {
            PonerMosca(c);
            yield return new WaitForSeconds(DuracionMosca(c));
        }

        // 5) Sale volando de la pantalla (arriba a la derecha)
        StartCoroutine(Huir());

        // 6) Espera a que el hombre termine el golpe
        while (!hombreTermino)
            yield return null;

        yield return new WaitForSeconds(esperaFinal);

        Terminar();
    }

    IEnumerator Huir()
    {
        Vector3 direccion = new Vector3(1f, 0.45f, 0f).normalized;
        int c = ESCAPA_FIN - 1;
        float t = 0f;

        while (mosca != null && t < 3f)
        {
            PonerMosca(c);
            c = c == ESCAPA_FIN ? ESCAPA_FIN - 1 : ESCAPA_FIN;

            float paso = 0f;
            while (paso < duracionMoscaResto)
            {
                paso += Time.deltaTime;
                t += Time.deltaTime;
                mosca.transform.position += direccion * velocidadHuida * Time.deltaTime;
                yield return null;
            }
        }

        if (mosca != null)
            mosca.enabled = false;
    }

    private int cuadroHombreActual = -1;
    private bool hombreTermino = false;

    IEnumerator AnimarHombre()
    {
        if (hombre == null || cuadrosHombre == null || cuadrosHombre.Length == 0)
        {
            hombreTermino = true;
            yield break;
        }

        hombre.enabled = true;

        // Se reproduce UNA vez y se queda en el ultimo cuadro
        for (int i = 0; i < cuadrosHombre.Length; i++)
        {
            cuadroHombreActual = i;
            hombre.sprite = cuadrosHombre[i];
            yield return new WaitForSeconds(duracionCuadroHombre);
        }

        hombreTermino = true;
    }

    void Terminar()
    {
        if (terminando)
            return;

        terminando = true;
        StopAllCoroutines();

        if (!string.IsNullOrEmpty(escenaSiguiente))
            SceneManager.LoadScene(escenaSiguiente);
    }

#if UNITY_EDITOR
    // Llena los cuadros automaticamente desde los archivos de Aseprite
    // la primera vez que se abre la escena en Unity.
    const string RUTA_FONDO = "Assets/Sprites/Menu/fondo animacion inicial.ase";
    const string RUTA_MOSCA = "Assets/Sprites/Menu/cinematicaInicial.aseprite";
    const string RUTA_HOMBRE = "Assets/Sprites/Menu/animacion hombre inicial.ase";

    void OnValidate()
    {
        if (Application.isPlaying)
            return;

        if (Vacio(cuadrosFondo) || Vacio(cuadrosMosca) || Vacio(cuadrosHombre))
            EditorApplication.delayCall += LlenarCuadros;
    }

    static bool Vacio(Sprite[] a)
    {
        return a == null || a.Length == 0 || a[0] == null;
    }

    [ContextMenu("Volver a cargar los cuadros")]
    void LlenarCuadros()
    {
        if (this == null)
            return;

        cuadrosFondo = Cargar(RUTA_FONDO);
        cuadrosMosca = Cargar(RUTA_MOSCA);
        cuadrosHombre = Cargar(RUTA_HOMBRE);

        if (fondo != null && cuadrosFondo.Length > 0) fondo.sprite = cuadrosFondo[0];
        if (mosca != null && cuadrosMosca.Length > 0) mosca.sprite = cuadrosMosca[0];
        if (hombre != null && cuadrosHombre.Length > 0) hombre.sprite = cuadrosHombre[cuadrosHombre.Length - 1];

        EditorUtility.SetDirty(this);
        if (fondo != null) EditorUtility.SetDirty(fondo);
        if (mosca != null) EditorUtility.SetDirty(mosca);
        if (hombre != null) EditorUtility.SetDirty(hombre);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    static Sprite[] Cargar(string ruta)
    {
        return AssetDatabase.LoadAllAssetsAtPath(ruta)
            .OfType<Sprite>()
            .OrderBy(s => Numero(s.name))
            .ToArray();
    }

    static int Numero(string nombre)
    {
        Match m = Regex.Match(nombre, @"(\d+)$");
        return m.Success ? int.Parse(m.Value) : 0;
    }
#endif
}
