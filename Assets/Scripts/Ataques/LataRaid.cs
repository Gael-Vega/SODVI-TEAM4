using System.Collections;
using UnityEngine;

// Lata de Raid que esta siempre en pantalla, pegada a un lado.
// Sube y baja todo el tiempo. Cada cierto tiempo:
//   1. elige uno de los 3 carriles (franjas horizontales de la pantalla),
//   2. se mueve a ese carril y se detiene,
//   3. hace la animacion del spray y escupe la nube de veneno por ese carril,
//   4. vuelve a subir y bajar.
public class LataRaid : MonoBehaviour
{
    public enum Lado { Derecha, Izquierda }

    [Header("Referencias")]
    public Camera camara;
    public Animator animator;
    [Tooltip("Prefab de la nube (Nube Veneno). Debe tener AtaqueMosca y MovimientoAtaque.")]
    public GameObject nubeVeneno;
    [Tooltip("Opcional: hijo de la lata en la boquilla. Si esta vacio, la nube sale del centro de la lata.")]
    public Transform puntoSalida;

    [Header("Posicion de la lata")]
    public Lado lado = Lado.Derecha;
    [Tooltip("Distancia desde la orilla de la pantalla.")]
    public float margenLado = 0.8f;
    [Tooltip("Espacio libre arriba (por ejemplo para el puntaje).")]
    public float margenArriba = 0.3f;
    public float margenAbajo = 0.3f;

    [Header("Carriles")]
    public int numeroCarriles = 3;

    [Header("Movimiento vertical")]
    public float velocidadVertical = 1.5f;
    [Tooltip("Velocidad con la que se acomoda en el carril antes de atacar.")]
    public float velocidadIrAlCarril = 4f;

    [Header("Tiempos de ataque")]
    public float esperaMinima = 3f;
    public float esperaMaxima = 6f;
    [Tooltip("Tiempo que se queda quieta en el carril antes del spray (aviso para el jugador).")]
    public float pausaAntesDeAtacar = 0.5f;
    public float pausaDespuesDeAtacar = 0.3f;

    [Header("Animacion del spray")]
    [Tooltip("Nombre del estado en el Animator (SprayD para la lata derecha, SprayI para la izquierda).")]
    public string estadoAnimacion = "SprayD";
    [Tooltip("Duracion de la animacion completa (5 cuadros a 12 fps = 0.42 s).")]
    public float duracionAnimacion = 0.42f;
    [Tooltip("En que momento de la animacion sale el gas (el cuadro de la boquilla).")]
    public float momentoDelGas = 0.17f;

    [Header("Gas")]
    public float velocidadGas = 5f;

    // Carril en el que esta atacando (-1 si no esta atacando).
    public int CarrilActual { get; private set; } = -1;

    private float abajo;
    private float arriba;
    private int direccionVertical = 1;
    private bool atacando = false;
    private EfectosMosca mosca;


    void Start()
    {
        if (camara == null)
        {
            camara = Camera.main;
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        CalcularLimites();

        // Colocar la lata en la orilla y en el carril de en medio.
        Vector3 posicion = transform.position;
        posicion.x = lado == Lado.Derecha
            ? camara.ViewportToWorldPoint(new Vector3(1, 0, 10)).x - margenLado
            : camara.ViewportToWorldPoint(new Vector3(0, 0, 10)).x + margenLado;
        posicion.y = CentroCarril(numeroCarriles / 2);
        transform.position = posicion;

        // Mientras se mueve, la animacion se queda quieta en el primer cuadro.
        DetenerAnimacion();

        mosca = FindFirstObjectByType<EfectosMosca>();

        StartCoroutine(CicloAtaques());
    }


    void CalcularLimites()
    {
        abajo = camara.ViewportToWorldPoint(new Vector3(0, 0, 10)).y + margenAbajo;
        arriba = camara.ViewportToWorldPoint(new Vector3(0, 1, 10)).y - margenArriba;
    }


    // Altura del centro de un carril (0 = el de abajo).
    public float CentroCarril(int carril)
    {
        float altoCarril = (arriba - abajo) / numeroCarriles;
        return abajo + altoCarril * (carril + 0.5f);
    }


    void Update()
    {
        // Mientras ataca, la corrutina controla la posicion.
        if (atacando)
            return;

        // Sube y baja entre el carril de abajo y el de arriba.
        float minimo = CentroCarril(0);
        float maximo = CentroCarril(numeroCarriles - 1);

        Vector3 posicion = transform.position;
        posicion.y += direccionVertical * velocidadVertical * Time.deltaTime;

        if (posicion.y >= maximo)
        {
            posicion.y = maximo;
            direccionVertical = -1;
        }
        else if (posicion.y <= minimo)
        {
            posicion.y = minimo;
            direccionVertical = 1;
        }

        transform.position = posicion;
    }


    IEnumerator CicloAtaques()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(esperaMinima, esperaMaxima));

            // Si la mosca ya perdio, la lata deja de atacar.
            if (mosca != null && mosca.PartidaTerminada)
                yield break;

            yield return StartCoroutine(Atacar());
        }
    }


    IEnumerator Atacar()
    {
        atacando = true;

        // 1. Elegir un carril al azar.
        int carril = Random.Range(0, numeroCarriles);
        CarrilActual = carril;
        float yCarril = CentroCarril(carril);

        // 2. Moverse hasta ese carril.
        while (Mathf.Abs(transform.position.y - yCarril) > 0.01f)
        {
            Vector3 posicion = transform.position;
            posicion.y = Mathf.MoveTowards(posicion.y, yCarril, velocidadIrAlCarril * Time.deltaTime);
            transform.position = posicion;
            yield return null;
        }

        // 3. Quedarse quieta un momento (aviso).
        yield return new WaitForSeconds(pausaAntesDeAtacar);

        // 4. Animacion del spray y el gas en el cuadro de la boquilla.
        animator.speed = 1f;
        animator.Play(estadoAnimacion, 0, 0f);

        yield return new WaitForSeconds(momentoDelGas);

        LanzarGas(yCarril);

        yield return new WaitForSeconds(duracionAnimacion - momentoDelGas);

        DetenerAnimacion();

        // 5. Volver a moverse.
        yield return new WaitForSeconds(pausaDespuesDeAtacar);

        CarrilActual = -1;
        atacando = false;
    }


    void LanzarGas(float yCarril)
    {
        if (nubeVeneno == null)
        {
            Debug.LogWarning("La lata de Raid no tiene asignado el prefab de la nube.");
            return;
        }

        Vector3 salida = puntoSalida != null ? puntoSalida.position : transform.position;
        salida.y = yCarril;   // la nube siempre va justo por el centro del carril
        salida.z = 0f;

        GameObject nube = Instantiate(nubeVeneno, salida, Quaternion.identity);

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirLata();

        MovimientoAtaque movimiento = nube.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.desplazarse = true;
            movimiento.velocidad = velocidadGas;
            movimiento.direccion = lado == Lado.Derecha ? Vector2.left : Vector2.right;
        }
    }


    void DetenerAnimacion()
    {
        if (animator == null)
            return;

        animator.Play(estadoAnimacion, 0, 0f);
        animator.speed = 0f;
    }


    // Dibuja los carriles en la vista Scene para poder ajustarlos.
    void OnDrawGizmosSelected()
    {
        Camera cam = camara != null ? camara : Camera.main;
        if (cam == null)
            return;

        float a = cam.ViewportToWorldPoint(new Vector3(0, 0, 10)).y + margenAbajo;
        float b = cam.ViewportToWorldPoint(new Vector3(0, 1, 10)).y - margenArriba;
        float izquierda = cam.ViewportToWorldPoint(new Vector3(0, 0, 10)).x;
        float derecha = cam.ViewportToWorldPoint(new Vector3(1, 0, 10)).x;
        float alto = (b - a) / numeroCarriles;

        Gizmos.color = Color.yellow;
        for (int i = 0; i <= numeroCarriles; i++)
        {
            float y = a + alto * i;
            Gizmos.DrawLine(new Vector3(izquierda, y, 0), new Vector3(derecha, y, 0));
        }
    }
}
