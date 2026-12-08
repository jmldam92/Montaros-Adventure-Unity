using UnityEngine;

public class SonidoEspada : MonoBehaviour
{
    public AudioClip sonidoEspada;
    private AudioSource audioSource;

    void Start()
    {
        // Inicializamos la referencia al componente de audio del objeto
        audioSource = GetComponent<AudioSource>();
    }

    // Método público diseñado para ser invocado mediante eventos de animación (Animation Events)
    public void PlaySwordSound()
    {
        // Verificación de seguridad para evitar errores nulos durante la reproducción
        if (audioSource != null && sonidoEspada != null)
        {
            // Reproducción de un disparo único de sonido para no interrumpir otros audios en curso
            audioSource.PlayOneShot(sonidoEspada);
        }
    }
}