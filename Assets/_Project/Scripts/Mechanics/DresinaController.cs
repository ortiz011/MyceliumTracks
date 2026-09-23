using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI; // <-- Importante añadir para usar la UI

[RequireComponent(typeof(Rigidbody))]
public class DresinaController : MonoBehaviour
{
    [Header("Configuración de Impulso")]
    [SerializeField] private float fuerzaImpulso = 800f;
    [SerializeField] private float fuerzaFreno = 5f;
    
    [Header("Acumulador de Ruido (Gameplay)")]
    public float nivelDeRuido = 0f;
    [SerializeField] private float ruidoPorImpulso = 15f;
    [SerializeField] private float disipacionRuido = 5f;

    [Header("Interfaz de Usuario")]
    [SerializeField] private Slider barraDeRuido; // Drag & Drop del Slider

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Application.targetFrameRate = 60;
    }

    void Update()
    {
        ManejarInput();
        ProcesarRuido();
        ActualizarUI();
    }

    private void ManejarInput()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AplicarImpulso();
        }

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            AplicarFreno();
        }
    }

    private void AplicarImpulso()
    {
        rb.AddForce(transform.forward * fuerzaImpulso, ForceMode.Impulse);
        nivelDeRuido += ruidoPorImpulso;
    }

    private void AplicarFreno()
    {
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, Time.deltaTime * fuerzaFreno);
            nivelDeRuido += 2f * Time.deltaTime;
        }
    }

    private void ProcesarRuido()
    {
        if (nivelDeRuido > 0)
        {
            nivelDeRuido -= disipacionRuido * Time.deltaTime;
            nivelDeRuido = Mathf.Clamp(nivelDeRuido, 0f, 100f);
        }
    }

    private void ActualizarUI()
    {
        if (barraDeRuido != null)
        {
            barraDeRuido.value = nivelDeRuido;
        }
    }
}