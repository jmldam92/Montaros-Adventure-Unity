using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaFondo : MonoBehaviour
{
    private static MusicaFondo instancia;
    private AudioSource miFuente;

    void Awake()
    {
        // Implementación del patrón Singleton para evitar que la música se duplique al recargar escenas
        if (instancia != null)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        // Permite que el objeto de audio persista a través de los cambios de nivel
        DontDestroyOnLoad(gameObject);

        miFuente = GetComponent<AudioSource>();
        // Suscripción al evento de carga de escena para gestionar el comportamiento del audio
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void Start()
    {
        SincronizarVolumen();
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        // Si el jugador regresa al menú, limpiamos la suscripción y destruimos el objeto para resetear el ciclo
        if (escena.name == "Menu")
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            Destroy(gameObject);
        }
        else
        {
            // Aseguramos que el volumen se mantenga actualizado según las preferencias del usuario en cada nivel
            SincronizarVolumen();
        }
    }

    public void SincronizarVolumen()
    {
        if (miFuente != null)
        {
            // Recuperamos el valor guardado en PlayerPrefs para aplicar el volumen configurado por el jugador
            miFuente.volume = PlayerPrefs.GetFloat("VolGuardado", 0.5f);
        }
    }

    void OnDestroy()
    {
        // Buena práctica: desvincular el evento al destruir el objeto para evitar fugas de memoria o errores
        SceneManager.sceneLoaded -= AlCargarEscena;
    }
}