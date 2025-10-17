using UnityEngine;

public class VideoPlayerAnimator : MonoBehaviour
{
    public RectTransform rawImageTransform;    // Referencia a la RawImage que se mueve
    public ArduinoReader arduinoReader;        // Referencia al contador de pasos

    // Posiciones inicial y final (en Y) para la imagen
    private float startY = -1797f;
    private float endY = -90f;

    public float animationSpeed = 5f;          // Velocidad de animación

    private float currentY;                    // Valor interpolado actual

    private void Start()
    {
        // Posición inicial
        currentY = startY;

        if (rawImageTransform != null)
        {
            var x = rawImageTransform.anchoredPosition.x;
            rawImageTransform.anchoredPosition = new Vector2(x, currentY);
        }
    }

    private void Update()
    {
        if (arduinoReader == null || rawImageTransform == null) return;

        // Normaliza 0–100 pasos → 0–1
        float progress = Mathf.Clamp01(arduinoReader.stepCount / 100f);

        // Objetivo con suavizado para evitar saltos bruscos
        float targetY = Mathf.SmoothStep(startY, endY, progress);

        // Interpolación suave hacia el objetivo
        currentY = Mathf.Lerp(currentY, targetY, Time.deltaTime * animationSpeed);

        // Aplica la posición
        rawImageTransform.anchoredPosition = new Vector2(
            rawImageTransform.anchoredPosition.x, currentY
        );
    }
}
