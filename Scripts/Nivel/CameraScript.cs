using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform objetivo;
    public float suavizado = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);

    void LateUpdate()
    {
        if (objetivo != null)
        {
            // Calculamos la posición ideal de la cámara sumando el desfase al objetivo
            Vector3 posicionDeseada = objetivo.position + offset;
            // Aplicamos una interpolación lineal para que el movimiento no sea brusco
            Vector3 posicionSuavizada = Vector3.Lerp(transform.position, posicionDeseada, suavizado);
            transform.position = posicionSuavizada;
        }
    }
}

