using UnityEngine;
using UnityEngine.UI;

public class EfectoVientoMenu : MonoBehaviour
{
    [Header("Configuración del Vuelo")]
    public float velocidadVuelo = 150f;

    [Header("Configuración del Meneo")]
    public float velocidadMeneo = 3f;
    [Tooltip("Grados de rotación máxima")]
    public float amplitudMeneo = 45f;

    [Header("Ajustes de Aparición")]
    public float margenAleatorioX = 600f;

    private RectTransform rect;
    private float desfase;
    private float limiteIzquierdo;
    private float limiteDerecho;
    private float yFija;

    void Start()
    {
        rect = GetComponent<RectTransform>();

        // Generamos un desfase aleatorio para que varios objetos no se muevan de forma idéntica
        desfase = Random.Range(0f, 10f);

        // Calculamos los límites de la pantalla basados en el ancho del Canvas para el re-posicionamiento
        Canvas canvas = GetComponentInParent<Canvas>();
        float anchoCanvas = canvas.GetComponent<RectTransform>().rect.width;

        limiteDerecho = (anchoCanvas / 2) + 150f;
        limiteIzquierdo = -(anchoCanvas / 2) - 150f;

        yFija = rect.anchoredPosition.y;

        // Posicionamiento inicial con un factor de aleatoriedad para evitar patrones repetitivos
        float arranqueInicial = Random.Range(0f, margenAleatorioX);
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x + arranqueInicial, yFija);
    }

    void Update()
    {
        // Desplazamiento constante hacia la izquierda simulando el empuje del viento
        rect.anchoredPosition += Vector2.left * velocidadVuelo * Time.deltaTime;

        // Cálculo de oscilación (meneo) mediante una función seno para dar un movimiento orgánico
        float angulo = Mathf.Sin(Time.time * velocidadMeneo + desfase) * amplitudMeneo;
        rect.localRotation = Quaternion.Euler(0, 0, angulo + 90f);

        // Si el objeto sale por el límite izquierdo, lo reubicamos a la derecha
        if (rect.anchoredPosition.x < limiteIzquierdo)
        {
            ResetearPosicion();
        }
    }

    void ResetearPosicion()
    {
        // Función para reciclar el objeto y devolverlo al inicio del ciclo visual
        float extraX = Random.Range(0f, margenAleatorioX);
        rect.anchoredPosition = new Vector2(limiteDerecho + extraX, yFija);
    }
}