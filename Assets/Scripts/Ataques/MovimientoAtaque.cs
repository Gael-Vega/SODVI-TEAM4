using UnityEngine;

public class MovimientoAtaque : MonoBehaviour
{
    [Header("Movimiento")]
    public bool desplazarse = true;
    public Vector2 direccion = Vector2.left;
    public float velocidad = 5f;
    public float tiempoVida = 5f;

    [Header("Orientacion")]
    public bool voltearHorizontalmente = true;

    void Start()
    {
        direccion = direccion.normalized;

        if (voltearHorizontalmente)
        {
            SpriteRenderer[] sprites =
                GetComponentsInChildren<SpriteRenderer>();

            foreach (SpriteRenderer sprite in sprites)
            {
                sprite.flipX = direccion.x < 0;
            }
        }

        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        if (!desplazarse)
            return;

        transform.Translate(
            direccion * velocidad * Time.deltaTime,
            Space.World
        );
    }
}