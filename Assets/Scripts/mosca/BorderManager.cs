using UnityEngine;

// Mantiene a la mosca dentro de la pantalla.
// Trabaja con el Rigidbody2D (en FixedUpdate) para no pelear con la fisica:
// antes movia el transform en LateUpdate y, con la interpolacion activada,
// la mosca temblaba o se salia un poco en las orillas.
// Corre despues de Movimiento, para corregir la velocidad que este puso.
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody2D))]
public class BorderManager : MonoBehaviour
{
    [Tooltip("Espacio extra que se deja en las orillas (en unidades).")]
    public float margen = 0.05f;

    [Tooltip("Activado: la mosca choca con la orilla de abajo. Desactivado: puede salir por abajo.")]
    public bool limitarAbajo = false;

    private Rigidbody2D rb;
    private Collider2D colisionador;
    private Camera cam;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        colisionador = GetComponent<Collider2D>();
        cam = Camera.main;
    }

    private void FixedUpdate()
    {
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null)
                return;
        }

        // Bordes reales de la camara (se recalculan por si cambia la ventana)
        float distancia = Mathf.Abs(cam.transform.position.z - transform.position.z);
        Vector2 min = cam.ViewportToWorldPoint(new Vector3(0, 0, distancia));
        Vector2 max = cam.ViewportToWorldPoint(new Vector3(1, 1, distancia));

        // Medio tamaño de la mosca, medido desde su posicion
        // (el collider puede no estar centrado y la mosca se voltea con la escala)
        Vector2 pos = rb.position;
        Vector2 izqAbajo = pos, derArriba = pos;
        if (colisionador != null)
        {
            Bounds b = colisionador.bounds;
            izqAbajo = (Vector2)b.min;
            derArriba = (Vector2)b.max;
        }

        float minX = min.x + margen + (pos.x - izqAbajo.x);
        float maxX = max.x - margen - (derArriba.x - pos.x);
        float minY = limitarAbajo
            ? min.y + margen + (pos.y - izqAbajo.y)
            : float.NegativeInfinity; // sin colision abajo
        float maxY = max.y - margen - (derArriba.y - pos.y);

        Vector2 limitada = new Vector2(
            Mathf.Clamp(pos.x, minX, maxX),
            Mathf.Clamp(pos.y, minY, maxY)
        );

        if (limitada != pos)
            rb.position = limitada;

        // Que el siguiente paso de fisica tampoco la saque: recortar la velocidad
        Vector2 v = rb.linearVelocity;
        Vector2 siguiente = limitada + v * Time.fixedDeltaTime;
        Vector2 siguienteLimitada = new Vector2(
            Mathf.Clamp(siguiente.x, minX, maxX),
            Mathf.Clamp(siguiente.y, minY, maxY)
        );
        if (siguienteLimitada != siguiente)
            rb.linearVelocity = (siguienteLimitada - limitada) / Time.fixedDeltaTime;
    }
}
