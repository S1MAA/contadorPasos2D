using UnityEngine;

public class ButtonPulse : MonoBehaviour
{
    public RectTransform buttonTransform; // El botón que quieres animar
    public float pulseSpeed = 2f; // Velocidad de la animación
    public float scaleAmount = 0.2f; // Cantidad de escalado adicional

    private Vector3 originalScale;

    private void Start()
    {
        if (buttonTransform == null)
        {
            Debug.LogError("La referencia al botón no está asignada.");
            return;
        }

        originalScale = buttonTransform.localScale;
    }

    private void Update()
    {
        if (buttonTransform != null)
        {
            // Animación de pulsación (agrandar y achicar)
            float scale = 1 + Mathf.Sin(Time.time * pulseSpeed) * scaleAmount;
            buttonTransform.localScale = originalScale * scale;
        }
    }
}
