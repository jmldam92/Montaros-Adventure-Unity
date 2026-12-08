using UnityEngine;
using UnityEngine.SceneManagement;

public class ZonaMuerte : MonoBehaviour
{
    // Método que detecta la entrada de cualquier objeto en el área de peligro (caídas)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos si el objeto que ha caído es el jugador
        if (collision.CompareTag("Player"))
        {
            // Limpieza de datos estáticos antes de reiniciar para evitar errores en el contador de gemas
            ColeccionableGema.ReiniciarContadorManual();

            // Recarga inmediata de la escena actual para devolver al jugador al punto de inicio
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}