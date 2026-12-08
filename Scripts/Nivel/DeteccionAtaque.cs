using UnityEngine;

public class DeteccionAtaque : MonoBehaviour
{
    // Método que se activa automáticamente cuando un objeto entra en el área del Trigger
    private void OnTriggerEnter2D(Collider2D otro)
    {
        // Verificamos mediante el sistema de Tags si el objeto impactado es un enemigo
        if (otro.CompareTag("Enemigo"))
        {
            // Confirmación visual en la consola de Unity para depuración del sistema de combate
            Debug.Log("¡Golpeaste al enemigo!");

        }
    }
}