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
    [Tooltip("Arrastra aqui el Animator Controller de 'Raqueta Electrica inicio' (flechita del archivo). Si esta vacio, se salta la animacion de inicio.")]
    public RuntimeAnimatorController controladorInicioRaqueta;
    [Tooltip("Segundos que dura la animacion de inicio (5 x 0.1 + 0.15).")]
    public float duracionInicioRaqueta = 0.65f;
    [Tooltip("Velocidad con la que la raqueta avanza en fila hacia la izquierda.")]
    public float velocidadRaqueta = 6f;
    [Tooltip("Tamaño de la colision comparada con el dibujo de la raqueta (1 = igual al dibujo).")]
    public float colisionRaqueta = 1f;

    // Medidas del dibujo de la raqueta en la animacion Movimiento (en unidades, sin escala).
    // El dibujo esta a la izquierda del punto de apoyo del lienzo de 438x280.
    private readonly Vector2 centroDibujoRaqueta = new Vector2(-1.09f, 1.445f);
    private readonly Vector2 tamanoDibujoRaqueta = new Vector2(1.36f, 2.29f);
    public GameObject periodico;
    public GameObject nubeVenenoIzquierda;
    public GameObject nubeVenenoDerecha;

    [Header("Personaje")]
    public Transform personaje;

    [Header("Spray")]
    [Tooltip("Desactivado: el spray lo hace la Lata Raid que esta siempre en pantalla.")]
    public bool incluirSpray = false;

    [Header("Tiempos")]
    public float tiempoAdvertencia = 1.5f;
    public float esperaMinima = 3.5f;
    public float esperaMaxima = 5.5f;

    [Header("Altura de los ataques")]
    public float margenBorde = 0.5f;

    private EfectosMosca efectosMosca;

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

        if (personaje != null)
            efectosMosca = personaje.GetComponentInParent<EfectosMosca>();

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
        while (!MoscaPerdio())
        {
            float espera = Random.Range(
                esperaMinima,
                esperaMaxima
            );

            yield return new WaitForSeconds(espera);

            // Si perdio mientras esperaba, ya no lanzar mas ataques
            if (MoscaPerdio())
                yield break;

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

    bool MoscaPerdio()
    {
        return personaje == null ||
            (efectosMosca != null && efectosMosca.PartidaTerminada);
    }

    // --------------------------------
    // ATAQUE CON RAQUETA
    // --------------------------------

    IEnumerator AtaqueRaqueta()
    {
        // Se elige un carril: 0 = arriba, 1 = centro, 2 = abajo
        int carril = Random.Range(0, 3);
        float altoCarril = (arriba - abajo) / 3f;
        float yCarril = arriba - altoCarril * (carril + 0.5f);

        // El aviso aparece en la orilla derecha: esquina superior, centro o esquina inferior
        Vector3 posicionAviso = new Vector3(derecha - margenBorde, yCarril, 0f);

        GameObject advertencia = Instantiate(
            trianguloAdvertencia,
            posicionAviso,
            Quaternion.identity
        );

        yield return new WaitForSeconds(tiempoAdvertencia);

        Destroy(advertencia);

        GameObject ataque = Instantiate(
            raqueta,
            Vector3.zero,
            Quaternion.identity
        );

        ataque.transform.localScale *= escalaRaqueta;
        float escala = Mathf.Abs(ataque.transform.localScale.y);
        Vector2 tamano = tamanoDibujoRaqueta * escala;

        // El dibujo de la raqueta queda donde estaba el aviso (sin salirse de la pantalla)
        Vector3 centro = posicionAviso;
        centro.x = Mathf.Min(centro.x, derecha - tamano.x / 2f);
        centro.y = Mathf.Clamp(centro.y, abajo + tamano.y / 2f, arriba - tamano.y / 2f);
        ataque.transform.position = centro - (Vector3)(centroDibujoRaqueta * escala);

        // Movimiento: quieta durante el inicio, luego avanza en fila a la izquierda
        MovimientoAtaque movimiento = ataque.GetComponent<MovimientoAtaque>();
        if (movimiento != null)
        {
            movimiento.desplazarse = false;
            movimiento.seguirObjetivo = false;
            movimiento.voltearHorizontalmente = false; // el dibujo ya mira a la izquierda
            movimiento.direccion = Vector2.left;
            movimiento.velocidad = velocidadRaqueta;
            movimiento.tiempoVida = 60f; // la borramos nosotros al salir de la pantalla
        }

        // Colision del tamaño del dibujo, apagada durante el inicio
        Collider2D colision = ataque.GetComponent<Collider2D>();
        CapsuleCollider2D capsula = colision as CapsuleCollider2D;
        if (capsula != null)
        {
            capsula.offset = centroDibujoRaqueta;
            capsula.size = tamanoDibujoRaqueta * colisionRaqueta;
            capsula.direction = CapsuleDirection2D.Vertical;
        }
        if (colision != null)
            colision.enabled = false;

        // Cuerpo cinematico para que detecte a la mosca aunque este quieta
        Rigidbody2D cuerpo = ataque.GetComponent<Rigidbody2D>();
        if (cuerpo == null)
            cuerpo = ataque.AddComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.useFullKinematicContacts = true;
        cuerpo.sleepMode = RigidbodySleepMode2D.NeverSleep;

        AtaqueMosca dano = ataque.GetComponent<AtaqueMosca>();
        if (dano != null)
        {
            dano.usarVentanaDanio = false;
            dano.destruirAlImpactar = false;
        }

        // 1) Animacion de inicio (archivo "Raqueta Electrica inicio")
        Animator animador = ataque.GetComponent<Animator>();
        RuntimeAnimatorController controladorMovimiento =
            animador != null ? animador.runtimeAnimatorController : null;

        if (animador != null && controladorInicioRaqueta != null)
        {
            animador.runtimeAnimatorController = controladorInicioRaqueta;
            yield return new WaitForSeconds(duracionInicioRaqueta);
        }

        if (ataque == null)
            yield break;

        // 2) Animacion de movimiento (archivo "Raqueta Electrica") y avanza en fila
        if (animador != null && controladorMovimiento != null)
            animador.runtimeAnimatorController = controladorMovimiento;

        if (colision != null)
            colision.enabled = true;

        if (movimiento != null)
            movimiento.desplazarse = true;

        // Se borra cuando ya salio por la izquierda
        float recorrido = (centro.x - izquierda) + tamano.x;
        Destroy(ataque, recorrido / Mathf.Max(velocidadRaqueta, 0.1f) + 0.2f);
    }

    Vector3 AvisoPeriodico()
    {
        return new Vector3(
            Mathf.Clamp(personaje.position.x, izquierda + margenBorde, derecha - margenBorde),
            arriba - margenBorde,
            0f
        );
    }

    Vector3 PosicionMosca()
    {
        return new Vector3(
            Mathf.Clamp(personaje.position.x, izquierda + 1f, derecha - 1f),
            Mathf.Clamp(personaje.position.y, abajo + 1f, arriba - 1f),
            0f
        );
    }


    // --------------------------------
    // ATAQUE CON PERIODICO
    // --------------------------------

    IEnumerator AtaquePeriodico()
    {
        // Aviso arriba de la pantalla, siguiendo a la mosca de izquierda a derecha
        GameObject advertencia = null;
        if (trianguloAdvertencia != null)
            advertencia = Instantiate(trianguloAdvertencia, AvisoPeriodico(), Quaternion.identity);

        float t = 0f;
        while (t < tiempoAdvertencia)
        {
            t += Time.deltaTime;
            if (advertencia != null)
                advertencia.transform.position = AvisoPeriodico();
            yield return null;
        }

        if (advertencia != null)
            Destroy(advertencia);

        if (MoscaPerdio())
            yield break;

        // Obtener la posición actual del personaje
        float x = personaje.position.x;
        float y = (arriba + abajo) / 2f;

        Vector3 posicionPeriodico = new Vector3(x, y, 0);

        if (AudioManager.Instance != null)
            AudioManager.Instance.ReproducirPeriodico();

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