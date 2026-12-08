using UnityEngine;
using UnityEngine.UI;

public class ControladorVolumen : MonoBehaviour
{
    public Slider miSlider;

    void Start()
    {
        // Verificamos si existe un valor de volumen previo para inicializar el sistema
        if (!PlayerPrefs.HasKey("VolGuardado"))
        {
            PlayerPrefs.SetFloat("VolGuardado", 1f);
        }

        float vol = PlayerPrefs.GetFloat("VolGuardado");

        if (miSlider != null)
        {
            // Configuración del Slider: limpieza de eventos y asignación de rangos y valor guardado
            miSlider.onValueChanged.RemoveAllListeners();
            miSlider.minValue = 0f;
            miSlider.maxValue = 1f;
            miSlider.value = vol;
            // Suscripción dinámica al evento de cambio de valor del Slider
            miSlider.onValueChanged.AddListener(ActualizarVolumenGeneral);
        }

        // Pequeño retardo para asegurar que los AudioSources estén listos antes de aplicar el volumen
        Invoke("AplicarVolumenInicial", 0.05f);
    }

    void AplicarVolumenInicial()
    {
        ActualizarVolumenGeneral(PlayerPrefs.GetFloat("VolGuardado"));
    }

    public void ActualizarVolumenGeneral(float valor)
    {
        // Persistencia de datos para que el ajuste de volumen se mantenga entre sesiones
        PlayerPrefs.SetFloat("VolGuardado", valor);

        // Actualización en tiempo real del AudioSource en el menú
        GameObject objMenu = GameObject.Find("SonidoAmbiente");
        if (objMenu != null)
        {
            AudioSource fuenteMenu = objMenu.GetComponent<AudioSource>();
            if (fuenteMenu != null) fuenteMenu.volume = valor;
        }

        // Actualización en tiempo real del AudioSource principal del juego
        GameObject objJuego = GameObject.Find("MusicManager");
        if (objJuego != null)
        {
            AudioSource fuenteJuego = objJuego.GetComponent<AudioSource>();
            if (fuenteJuego != null) fuenteJuego.volume = valor;
        }
    }
}