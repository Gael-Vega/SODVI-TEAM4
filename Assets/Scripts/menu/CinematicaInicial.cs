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
// - "moscaVol"                 -> la mosca volando cuando huye
// - "animacion hombre "        -> la sombra del hombre que llega y levanta el periodico
// - "animacion hombre inicial" -> el periodico que cae sobre la fruta
// Al terminar (o al presionar Espacio / Enter / Esc / Start) carga la escena del juego.
public class CinematicaInicial : MonoBehaviour
{
    [Header("Objetos de la escena")]
    public SpriteRenderer fondo;
    public SpriteRenderer mosca;
    public SpriteRenderer hombre;
    [Tooltip("El periodico del golpe (va encima de la sombra).")]
    public SpriteRenderer golpe;

    [Header("Cuadros (se llenan solos en el editor)")]
    public Sprite[] cuadrosFondo;
    public Sprite[] cuadrosMosca;
    public Sprite[] cuadrosHombre;
    public Sprite[] cuadrosGolpe;
    public Sprite[] cuadrosVuelo;
    [HideInInspector] public int versionCuadros = 0;

    [Header("Velocidad de cada animacion (segundos por cuadro)")]
    public float duracionCuadroFondo = 0.1f;
    public float duracionCuadroHombre = 0.1f;
    public float duracionManos = 0.11f;      // cuadros 1-4 de la mosca
    public float duracionMoscaResto = 0.15f; // cuadros 5-16 de la mosca
    public float duracionVuelo = 0.05f;      // moscaVol

    [Header("Guion (segundos)")]
    [Tooltip("Cuanto tiempo se frota las manos al inicio.")]
    public float tiempoManos = 1.5f;
    [Tooltip("Cuanto tiempo camina sobre la fruta.")]
    public float tiempoCaminando = 0.8f;
    [Tooltip("Cuanto se mueve a la derecha mientras camina (unidades).")]
    public float distanciaCaminando = 0.25f;
    [Tooltip("Ajuste al cambiar de 'escapando' a 'moscaVol' para que no brinque (unidades).")]
    public Vector2 ajusteVuelo = new Vector2(0.55f, 0.15f);
    [Tooltip("Cuadro del hombre en el que aparece el periodico. -1 = automatico: " +
             "Aseprite solo exporta los cuadros con dibujo (los ultimos 4), asi que van al final.")]
    public int primerCuadroGolpe = -1;
    [Tooltip("Cuadro del hombre en el que la mosca se da cuenta y escapa (empieza en 0).")]
    public int cuadroHombreSusto = 8;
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

#if UNITY_EDITOR
        // Si se entra a la cinematica desde el menu sin haber abierto/guardado
        // esta escena, los cuadros pueden venir vacios: cargarlos aqui.
        if (FaltanCuadros())
            LlenarCuadros();
#endif

        if (hombre != null)
            hombre.enabled = false;

        if (golpe != null)
            golpe.enabled = false;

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
            if (cuadrosFondo[i] != null)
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
        if (mosca != null && cuadrosMosca != null && cuadro < cuadrosMosca.Length && cuadrosMosca[cuadro] != null)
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
        bool hayVuelo = cuadrosVuelo != null && cuadrosVuelo.Length > 0;
        float duracion = hayVuelo ? duracionVuelo : duracionMoscaResto;
        int c = 0;
        float t = 0f;

        // Cambia al sprite de la mosca volando en el mismo lugar
        if (hayVuelo && mosca != null)
            mosca.transform.position += (Vector3)ajusteVuelo;

        while (mosca != null && t < 3f)
        {
            if (hayVuelo)
            {
                Sprite v = cuadrosVuelo[c % cuadrosVuelo.Length];
                if (v != null)
                    mosca.sprite = v;
            }
            else
            {
                PonerMosca(c % 2 == 0 ? ESCAPA_FIN - 1 : ESCAPA_FIN);
            }
            c++;

            float paso = 0f;
            while (paso < duracion)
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
            if (cuadrosHombre[i] != null)
                hombre.sprite = cuadrosHombre[i];

            // El periodico va en otro archivo con los mismos cuadros
            // El archivo del periodico solo trae los cuadros con dibujo
            // (Frame_0 = cuadro 19 de la animacion), asi que se alinean al final.
            if (golpe != null && cuadrosGolpe != null && cuadrosGolpe.Length > 0)
            {
                int inicio = primerCuadroGolpe >= 0
                    ? primerCuadroGolpe
                    : cuadrosHombre.Length - cuadrosGolpe.Length;
                int k = i - inicio;
                Sprite g = (k >= 0 && k < cuadrosGolpe.Length) ? cuadrosGolpe[k] : null;
                golpe.enabled = g != null;
                if (g != null)
                    golpe.sprite = g;
            }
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
    const string RUTA_HOMBRE = "Assets/Sprites/Menu/animacion hombre .ase";
    const string RUTA_GOLPE = "Assets/Sprites/Menu/animacion hombre inicial.ase";
    const string RUTA_VUELO = "Assets/Sprites/Menu/moscaVol.aseprite";
    const int VERSION_CUADROS = 3; // subir este numero si cambian los sprites

    void OnValidate()
    {
        if (Application.isPlaying)
            return;

        if (FaltanCuadros())
            EditorApplication.delayCall += LlenarCuadros;
    }

    bool FaltanCuadros()
    {
        return versionCuadros < VERSION_CUADROS ||
            Vacio(cuadrosFondo) || Vacio(cuadrosMosca) || Vacio(cuadrosHombre) ||
            Vacio(cuadrosGolpe) || Vacio(cuadrosVuelo);
    }

    static bool Vacio(Sprite[] a)
    {
        return a == null || a.Length == 0 || System.Array.TrueForAll(a, x => x == null);
    }

    [ContextMenu("Volver a cargar los cuadros")]
    void LlenarCuadros()
    {
        if (this == null)
            return;

        cuadrosFondo = Cargar(RUTA_FONDO);
        cuadrosMosca = Cargar(RUTA_MOSCA);
        cuadrosHombre = Cargar(RUTA_HOMBRE);
        cuadrosGolpe = Cargar(RUTA_GOLPE);
        cuadrosVuelo = Cargar(RUTA_VUELO);
        versionCuadros = VERSION_CUADROS;

        if (fondo != null && cuadrosFondo.Length > 0) fondo.sprite = cuadrosFondo[0];
        if (mosca != null && cuadrosMosca.Length > 0) mosca.sprite = cuadrosMosca[0];
        if (hombre != null && cuadrosHombre.Length > 0) hombre.sprite = cuadrosHombre[cuadrosHombre.Length - 1];
        if (golpe != null && cuadrosGolpe.Length > 0) golpe.sprite = cuadrosGolpe[cuadrosGolpe.Length - 1];

        if (Application.isPlaying)
            return;

        EditorUtility.SetDirty(this);
        if (fondo != null) EditorUtility.SetDirty(fondo);
        if (mosca != null) EditorUtility.SetDirty(mosca);
        if (hombre != null) EditorUtility.SetDirty(hombre);
        if (golpe != null) EditorUtility.SetDirty(golpe);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
    }

    // Devuelve los sprites acomodados por numero de cuadro (Frame_N va en la posicion N).
    // Los cuadros vacios de Aseprite no generan sprite y quedan en null.
    static Sprite[] Cargar(string ruta)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Sprite>().ToArray();
        if (sprites.Length == 0)
            return new Sprite[0];

        int total = sprites.Max(sp => Numero(sp.name)) + 1;
        Sprite[] cuadros = new Sprite[total];
        foreach (Sprite sp in sprites)
            cuadros[Numero(sp.name)] = sp;
        return cuadros;
    }

    static int Numero(string nombre)
    {
        Match m = Regex.Match(nombre, @"(\d+)$");
        return m.Success ? int.Parse(m.Value) : 0;
    }
#endif
}
