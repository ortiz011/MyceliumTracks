using UnityEngine;
using UnityEngine.SceneManagement; // Requerido para reiniciar la escena

public class EnemigoCiego : MonoBehaviour
{
    [Header("Ajustes de Detección")]
    [SerializeField] private float umbralDeRiesgo = 30f;
    [SerializeField] private float radioDeteccion = 12f;
    [SerializeField] private float tiempoParaAtacar = 1.5f;

    [Header("Referencias")]
    [SerializeField] private DresinaController dresina;
    
    private Renderer rend;
    private float contadorAtaque = 0f;

    void Start()
    {
        rend = GetComponent<Renderer>();
        
        if (dresina == null)
        {
            dresina = FindAnyObjectByType<DresinaController>();
        }
    }

    void Update()
    {
        if (dresina == null) return;

        float distancia = Vector3.Distance(transform.position, dresina.transform.position);

        if (distancia <= radioDeteccion)
        {
            if (dresina.nivelDeRuido > umbralDeRiesgo)
            {
                // El enemigo detecta vibraciones
                rend.material.color = Color.red;
                contadorAtaque += Time.deltaTime;

                Debug.LogWarning($"¡EL CIEGO TE ESCUCHA! Atacando en: {tiempoParaAtacar - contadorAtaque:F1}s");

                // Si el jugador permanece en ruido demasiado tiempo dentro del rango
                if (contadorAtaque >= tiempoParaAtacar)
                {
                    EjecutarGameOver();
                }
            }
            else
            {
                // La dresina pasa con inercia y sigilo
                rend.material.color = Color.yellow; 
                contadorAtaque = Mathf.Max(0f, contadorAtaque - Time.deltaTime);
            }
        }
        else
        {
            rend.material.color = Color.white;
            contadorAtaque = 0f;
        }
    }

    private void EjecutarGameOver()
    {
        Debug.LogError("¡HAS SIDO ATRAPADO! Reiniciando nivel...");
        // Reinicia la escena activa
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}