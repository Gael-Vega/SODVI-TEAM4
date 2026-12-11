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
    [Tooltip("Segundos desde que aparece hasta que empieza el golpe (ahi se activa la colision).")]
    public float inicioGolpeRaqueta = 0.4f;
    [Tooltip("Segundos en que termina el golpe (ahi se apaga la colision).")]
    public float finGolpeRaqueta = 1.05f;
    [Tooltip("Segundos que dura la raqueta (la animacion completa dura 1.15).")]
    public float duracionRaqueta = 1.2f;
    [Tooltip("Tamaño de la zona que pega, comparada con el dibujo (0.5 = la mitad).")]
    public float zonaGolpeRaqueta = 0.9f;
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

        // La raqueta aparece justo donde estaba el aviso
        Vector3 posicion = posicionAviso;

        GameObject ataque = Instantiate(
            raqueta,
            posicion,
            Quaternion.identity
        );

        ataque.transform.localScale *= escalaRaqueta;

        MovimientoAtaque movimiento =
            ataque.GetComponent<MovimientoAtaque>();

        if (movimiento != null)
        {
            movimiento.desplazarse = false;
            movimiento.seguirObjetivo = false;
            movimiento.voltearHorizontalmente = false;
        }

        // Centrar el dibujo de la raqueta sobre la mosca
        SpriteRenderer sprite = ataque.GetComponentInChildren<SpriteRenderer>();
        if (sprite != null && sprite.sprite != null)
        {
            ataque.transform.position += posicion - sprite.bounds.center;

            // Si se sale de la pantalla, recorrerla lo justo para que se vea completa
            Bounds b = sprite.bounds;
            Vector3 ajuste = Vector3.zero;
            if (b.max.x > derecha) ajuste.x = derecha - b.max.x;
            if (b.min.x < izquierda) ajuste.x = izquierda - b.min.x;
            if (b.max.y > arriba) ajuste.y = arriba - b.max.y;
            if (b.min.y < abajo) ajuste.y = abajo - b.min.y;
            ataque.transform.position += ajuste;

            // Poner la colision en el centro del dibujo
            CapsuleCollider2D capsula = ataque.GetComponent<CapsuleCollider2D>();
            if (capsula != null)
            {
                capsula.offset = sprite.sprite.bounds.center;
                capsula.size = (Vector2)sprite.sprite.bounds.size * zonaGolpeRaqueta;
                capsula.direction = CapsuleDirection2D.Horizontal;
            }
        }

        // Cuerpo fisico cinematico: asi Unity detecta el golpe aunque
        // la mosca este quieta (su Rigidbody2D se "duerme" y no detecta
        // colisiones que se encienden encima de ella).
        Rigidbody2D cuerpo = ataque.GetComponent<Rigidbody2D>();
        if (cuerpo == null)
            cuerpo = ataque.AddComponent<Rigidbody2D>();
        cuerpo.bodyType = RigidbodyType2D.Kinematic;
        cuerpo.useFullKinematicContacts = true;
        cuerpo.sleepMode = RigidbodySleepMode2D.NeverSleep;

        // La colision solo esta activa durante el golpe
        AtaqueMosca dano = ataque.GetComponent<AtaqueMosca>();
        if (dano != null)
        {
            dano.usarVentanaDanio = true;
            dano.inicioDanio = inicioGolpeRaqueta;
            dano.finDanio = finGolpeRaqueta;
            dano.destruirAlImpactar = false; // que termine el golpe aunque ya pego
        }

        // Se quita al terminar la animacion
        Destroy(ataque, duracionRaqueta);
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
        yield return new WaitForSeconds(tiempoAdvertencia);

        // Obtener la posición actual del personaje
        float x = personaje.position.x;
        float y = (arriba + abajo) / 2f;

        Vector3 posicionPeriodico = new Vector3(x, y, 0);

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