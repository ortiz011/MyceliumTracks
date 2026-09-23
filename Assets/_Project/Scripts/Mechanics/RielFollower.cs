using UnityEngine;
using UnityEngine.Splines;
using Unity.Mathematics; // Requerido para proyectar la posición matemática en el Spline

public class RielFollower : MonoBehaviour
{
    [Header("Configuración de Vía")]
    [SerializeField] private SplineContainer viaActual;

    private Rigidbody rb;
    private DresinaController controller;
    private float distanciaEnRiel = 0f;
    private float longitudTotalRiel;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        controller = GetComponent<DresinaController>();

        if (viaActual != null)
        {
            longitudTotalRiel = viaActual.CalculateLength();
        }
    }

    void FixedUpdate()
    {
        if (viaActual == null || controller == null) return;

        // Extraer la velocidad actual que el Rigidbody le da a la dresina
        float velocidadActual = rb.linearVelocity.magnitude;

        // Avanzar la distancia sobre la curva del riel
        distanciaEnRiel += velocidadActual * Time.fixedDeltaTime;
        
        // Convertir la distancia a un porcentaje (0.0 a 1.0)
        float progreso = Mathf.Clamp01(distanciaEnRiel / longitudTotalRiel);

        // Evaluar la posición y la orientación exacta
        Vector3 posicionEnRiel = viaActual.EvaluatePosition(progreso);
        Vector3 direccionRiel = viaActual.EvaluateTangent(progreso);

        if (direccionRiel != Vector3.zero)
        {
            rb.MovePosition(posicionEnRiel);
            rb.MoveRotation(Quaternion.LookRotation(direccionRiel));
        }
    }

    public void AsignarNuevaVia(SplineContainer nuevaVia)
    {
        if (nuevaVia == null || nuevaVia == viaActual) return;

        viaActual = nuevaVia;
        longitudTotalRiel = viaActual.CalculateLength();

        // 1. Convertir la posición global de la dresina al espacio local del nuevo Spline
        Vector3 posicionLocal = viaActual.transform.InverseTransformPoint(transform.position);

        // 2. Calcular el punto más cercano en el sistema de coordenadas correcto
        SplineUtility.GetNearestPoint(
            viaActual.Spline, 
            (float3)posicionLocal, 
            out float3 nearestPoint, 
            out float t
        );

        // 3. Asignar el porcentaje exacto sobre la longitud total de la vía
        distanciaEnRiel = t * longitudTotalRiel;
    }
}