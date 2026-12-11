using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody2D))]
public class BorderManager : MonoBehaviour
{
    [Tooltip("Espacio extra que se deja en las orillas.")]
    public float margen = 0.0f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Camera cam;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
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

        float distancia = Mathf.Abs(
            cam.transform.position.z - transform.position.z
        );

        Vector2 min = cam.ViewportToWorldPoint(
            new Vector3(0, 0, distancia)
        );

        Vector2 max = cam.ViewportToWorldPoint(
            new Vector3(1, 1, distancia)
        );

        Vector2 pos = rb.position;

        Vector2 minSprite = pos;
        Vector2 maxSprite = pos;

        if (spriteRenderer != null)
        {
            Bounds bounds = spriteRenderer.bounds;

            minSprite = bounds.min;
            maxSprite = bounds.max;
        }

        float minX = min.x + margen + (pos.x - minSprite.x);
        float maxX = max.x - margen - (maxSprite.x - pos.x);

        float minY = min.y + margen + (pos.y - minSprite.y);
        float maxY = max.y - margen - (maxSprite.y - pos.y);

        Vector2 limitada = new Vector2(
            Mathf.Clamp(pos.x, minX, maxX),
            Mathf.Clamp(pos.y, minY, maxY)
        );

        if (limitada != pos)
            rb.position = limitada;

        Vector2 velocidad = rb.linearVelocity;

        Vector2 siguiente = limitada +
            velocidad * Time.fixedDeltaTime;

        Vector2 siguienteLimitada = new Vector2(
            Mathf.Clamp(siguiente.x, minX, maxX),
            Mathf.Clamp(siguiente.y, minY, maxY)
        );

        if (siguienteLimitada != siguiente)
        {
            rb.linearVelocity =
                (siguienteLimitada - limitada) / Time.fixedDeltaTime;
        }
    }
}