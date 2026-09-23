using UnityEngine;

public class EnemigoCiego : MonoBehaviour
{
    [Header("Ajustes de Detección")]
    [SerializeField] private float umbralDeRiesgo = 30f; // Ruido máximo permitido
    [SerializeField] private float radioDeteccion = 12f;  // Distancia a la que escucha

    [Header("Referencias")]
    [SerializeField] private DresinaController dresina;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        
        // Buscar la dresina automáticamente si no está asignada
        if (dresina == null)
        {
            dresina = FindAnyObjectByType<DresinaController>();
        }
    }

    void Update()
    {
        if (dresina == null) return;

        float distancia = Vector3.Distance(transform.position, dresina.transform.position);

        // Si la dresina está dentro del radio de escucha
        if (distancia <= radioDeteccion)
        {
            if (dresina.nivelDeRuido > umbralDeRiesgo)
            {
                // ¡ALERTA! El enemigo detectó vibraciones
                rend.material.color = Color.red;
                Debug.LogWarning("⚠️ ¡EL CIEGO TE ESCUCHÓ! ATACANDO...");
            }
            else
            {
                // La dresina pasó cerca pero en silencio (deslizándose)
                rend.material.color = Color.yellow; 
            }
        }
        else
        {
            // Fuera de alcance / Reposo
            rend.material.color = Color.white;
        }
    }

    // Dibujar el radio de escucha en el editor para visualizarlo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}