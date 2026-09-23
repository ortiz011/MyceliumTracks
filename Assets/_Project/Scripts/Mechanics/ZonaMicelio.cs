using UnityEngine;

public class ZonaMicelio : MonoBehaviour
{
    [Header("Ajustes de Ruido Ambiental")]
    [SerializeField] private float multiplicadorRuido = 25f;

    private void OnTriggerStay(Collider other)
    {
        // Si la dresina está cruzando sobre la zona de hongos
        DresinaController dresina = other.GetComponentInParent<DresinaController>();
        Rigidbody rb = other.GetComponentInParent<Rigidbody>();

        if (dresina != null && rb != null)
        {
            // Solo genera ruido extra si la vagoneta se está moviendo
            if (rb.linearVelocity.magnitude > 0.5f)
            {
                dresina.nivelDeRuido += multiplicadorRuido * Time.deltaTime;
            }
        }
    }
}