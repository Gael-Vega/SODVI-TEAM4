
using UnityEngine;

public class InicioAudioJuego : MonoBehaviour
{
    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ReproducirPersecucion();
        }
    }
}
