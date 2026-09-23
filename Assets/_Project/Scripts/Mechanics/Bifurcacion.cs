using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Splines;

public class Bifurcacion : MonoBehaviour
{
    [Header("Rutas de Salida")]
    [SerializeField] private SplineContainer viaIzquierda;
    [SerializeField] private SplineContainer viaDerecha;

    [Header("Estado de la Aguja")]
    public bool irPorIzquierda = true;

    private void OnTriggerEnter(Collider other)
    {
        // Verificar si lo que entró al área de cambio es la Dresina
        RielFollower follower = other.GetComponentInParent<RielFollower>();
        if (follower != null)
        {
            // Asignar la vía seleccionada según la decisión del jugador
            if (irPorIzquierda && viaIzquierda != null)
            {
                follower.AsignarNuevaVia(viaIzquierda);
                Debug.Log("🔀 Desvío tomado: VÍA IZQUIERDA");
            }
            else if (!irPorIzquierda && viaDerecha != null)
            {
                follower.AsignarNuevaVia(viaDerecha);
                Debug.Log("🔀 Desvío tomado: VÍA DERECHA");
            }
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Presionar 'A' o Flecha Izquierda para elegir el riel izquierdo
        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            irPorIzquierda = true;
            Debug.Log("flecha <--- Vía Izquierda Preparada");
        }
        // Presionar 'D' o Flecha Derecha para elegir el riel derecho
        else if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            irPorIzquierda = false;
            Debug.Log("flecha ---> Vía Derecha Preparada");
        }
    }
}