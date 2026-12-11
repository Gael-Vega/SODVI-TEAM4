using UnityEngine;

public class BorderManager : MonoBehaviour
{
    private Vector2 _min;
    private Vector2 _max;

    private float _playerWidth;
    private float _playerHeight;
    private Collider2D _collider2D;

    private void Start()
    {
        // Bordes reales de la camara (funciona aunque la camara no este en 0,0)
        Camera cam = Camera.main;
        float distancia = Mathf.Abs(cam.transform.position.z - transform.position.z);
        _min = cam.ViewportToWorldPoint(new Vector3(0, 0, distancia));
        _max = cam.ViewportToWorldPoint(new Vector3(1, 1, distancia));

        _collider2D = GetComponent<Collider2D>();
        _playerWidth = _collider2D.bounds.extents.x;
        _playerHeight = _collider2D.bounds.extents.y;
 
    }

    private void LateUpdate()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.x = Mathf.Clamp(currentPosition.x, _min.x + _playerWidth, _max.x - _playerWidth);
        currentPosition.y = Mathf.Clamp(currentPosition.y, _min.y + _playerHeight, _max.y - _playerHeight);
        transform.position = currentPosition;
    }
}