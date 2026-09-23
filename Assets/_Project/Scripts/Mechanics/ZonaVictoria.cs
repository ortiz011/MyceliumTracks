using UnityEngine;

public class ZonaVictoria : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        DresinaController dresina = other.GetComponentInParent<DresinaController>();

        if (dresina != null)
        {
            Debug.Log("¡NIVEL COMPLETADO! Has escapado de la criatura en silencio.");
            // Aquí podrás cargar la siguiente escena de la cueva cuando tengas más niveles
        }
    }
}