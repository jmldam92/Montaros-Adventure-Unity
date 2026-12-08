using UnityEngine;

public class GestionPausa : MonoBehaviour
{
    public GameObject panelPausa;
    private bool juegoPausado = false;

    void Update()
    {
        // Detectamos la entrada del usuario para alternar el estado de pausa mediante teclas específicas
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (juegoPausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        juegoPausado = true;
        // Congelamos el tiempo del motor para detener físicas y animaciones
        Time.timeScale = 0f;
        panelPausa.SetActive(true);
    }

    public void Reanudar()
    {
        juegoPausado = false;
        // Restauramos el flujo normal del tiempo para retomar la ejecución del juego
        Time.timeScale = 1f;
        panelPausa.SetActive(false);
    }
}