using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Implementación del patrón Singleton para facilitar el acceso desde otros scripts
    public static GameManager instancia;
    public int gemasRecogidas = 0;
    public TextMeshProUGUI textoMundo;

    void Awake()
    {
        // Aseguramos que solo exista una instancia activa del GameManager en la escena
        if (instancia == null)
        {
            instancia = this;
        }
    }

    public void SumarGema()
    {
        // Método centralizado para gestionar el incremento de coleccionables y actualizar la UI
        gemasRecogidas++;
        if (textoMundo != null)
        {
            textoMundo.text = "x" + gemasRecogidas;
        }
    }

    public void IrAlMenu()
    {
        // Restablecemos la escala de tiempo por si el juego estaba pausado
        Time.timeScale = 1f;

        // Limpieza de datos estáticos y contadores locales antes de cambiar de escena
        ColeccionableGema.ReiniciarContadorManual();

        gemasRecogidas = 0;

        SceneManager.LoadScene("Menu");
    }

    public void ReiniciarNivel()
    {
        // Recarga la escena actual utilizando el SceneManager
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}