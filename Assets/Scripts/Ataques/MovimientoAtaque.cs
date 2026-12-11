using UnityEngine;

public class MovimientoAtaque : MonoBehaviour
{
    [Header("Movimiento")]
    public bool desplazarse = true;
    public Vector2 direccion = Vector2.left;
    public float velocidad = 2.5f;
    public float tiempoVida = 5f;

    [Header("Orientacion")]
    public bool voltearHorizontalmente = true;

    [Header("Seguir a la mosca (raqueta)")]
    [Tooltip("Si esta activado, el ataque va girando hacia el objetivo mientras se mueve.")]
    public bool seguirObjetivo = false;
    public Transform objetivo;
    [Tooltip("Que tan rapido gira hacia la mosca. Mas alto = la sigue mas pegada.")]
    public float velocidadGiro = 2.5f;
    [Tooltip("Segundos que la persigue. Despues sigue derecho para que se pueda esquivar. 0 = siempre.")]
    public float tiempoSeguimiento = 2f;

    private SpriteRenderer[] sprites;
    private float tiempoVivo = 0f;
    private bool volteoInicial = false;

    void Start()
    {
        direccion = direccion.normalized;

        sprites = GetComponentsInChildren<SpriteRenderer>();
        Voltear();

        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        if (!desplazarse)
            return;

        tiempoVivo += Time.deltaTime;

        bool persiguiendo = seguirObjetivo && objetivo != null &&
            (tiempoSeguimiento <= 0f || tiempoVivo <= tiempoSeguimiento);

        if (persiguiendo)
        {
            Vector2 haciaObjetivo =
                ((Vector2)objetivo.position - (Vector2)transform.position);

            if (haciaObjetivo.sqrMagnitude > 0.01f)
            {
                direccion = Vector2.Lerp(
                    direccion,
                    haciaObjetivo.normalized,
                    velocidadGiro * Time.deltaTime
                ).normalized;

                Voltear();
            }
        }

        transform.Translate(
            direccion * velocidad * Time.deltaTime,
            Space.World
        );
    }

    void Voltear()
    {
        if (!voltearHorizontalmente || sprites == null)
            return;

        // Solo se voltea cuando de verdad cambia de lado,
        // para que no tiemble cuando va casi vertical
        if (Mathf.Abs(direccion.x) < 0.3f && volteoInicial)
            return;

        volteoInicial = true;

        foreach (SpriteRenderer sprite in sprites)
        {
            sprite.flipX = direccion.x < 0;
        }
    }
}