using UnityEngine;

public class Moneda : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3f;

    [Header("Animacion")]
    public float velocidadGiro = 180f;

    private float limiteIzquierdo;

    void Start()
    {
        Camera camara = Camera.main;

        limiteIzquierdo = camara != null
            ? camara.ViewportToWorldPoint(new Vector3(0, 0, 10)).x - 2f
            : -50f;
    }

    void Update()
    {
        // Borrar la moneda cuando ya salio de la pantalla
        if (transform.position.x < limiteIzquierdo)
        {
            Destroy(gameObject);
            return;
        }

        // La moneda se mueve hacia la izquierda
        transform.Translate(
            Vector2.left * velocidad * Time.deltaTime,
            Space.World
        );

        // Gira la moneda
        transform.Rotate(
            Vector3.up * velocidadGiro * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ContadorMonedas contador =
            other.GetComponentInParent<ContadorMonedas>();

        if (contador != null)
        {
            contador.AgregarMoneda();

            // Reproducir sonido al recoger la moneda.
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ReproducirMoneda();
            }

            Destroy(gameObject);
        }
    }
}



