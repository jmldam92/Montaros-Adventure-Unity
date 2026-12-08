using UnityEngine;

public class SincronizarViento : MonoBehaviour
{
    void Start()
    {
        // Recuperamos el componente de audio al inicio para ajustar sus parámetros
        AudioSource fuente = GetComponent<AudioSource>();
        if (fuente != null)
        {
            // Aplicamos el volumen guardado en las preferencias, con un valor por defecto de 1 (máximo)
            fuente.volume = PlayerPrefs.GetFloat("VolGuardado", 1f);
        }
    }
}