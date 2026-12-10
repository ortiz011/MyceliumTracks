using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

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
    [SerializeField] private Slider barraDeRuido;

    [Header("Efectos de Sonido (SFX)")]
    [SerializeField] private AudioSource canalImpulso;
    [SerializeField] private AudioSource canalRodamiento;
    [SerializeField] private AudioClip sonidoPalanca;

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
        ProcesarAudioRodamiento();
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

        // Reproducir golpe de palanca
        if (canalImpulso != null && sonidoPalanca != null)
        {
            canalImpulso.PlayOneShot(sonidoPalanca);
        }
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

    private void ProcesarAudioRodamiento()
    {
        if (canalRodamiento == null) return;

        float velocidad = rb.linearVelocity.magnitude;

        // Ajustar el volumen y pitch según la velocidad de la vagoneta
        if (velocidad > 0.2f)
        {
            if (!canalRodamiento.isPlaying) canalRodamiento.Play();
            
            canalRodamiento.volume = Mathf.Lerp(0.1f, 0.8f, velocidad / 15f);
            canalRodamiento.pitch = Mathf.Lerp(0.8f, 1.3f, velocidad / 15f);
        }
        else
        {
            if (canalRodamiento.isPlaying) canalRodamiento.Stop();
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