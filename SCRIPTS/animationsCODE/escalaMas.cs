using UnityEngine;

public class GrowImage : MonoBehaviour
{
    public RectTransform imageTransform; // La imagen que deseas animar
    public float growDuration = 1f; // Duración para que la imagen crezca desde escala 0

    private Vector3 targetScale; // Escala objetivo (escala inicial del objeto)
    private float growTimer = 0f; // Temporizador para el crecimiento
    private bool isGrowing = true; // Indica si está en el proceso de crecimiento

    private void Start()
    {
        if (imageTransform == null)
        {
            Debug.LogError("La referencia a la imagen no está asignada.");
            return;
        }

        // Guardar la escala inicial como la escala objetivo
        targetScale = imageTransform.localScale;

        // Inicialmente, poner la escala en 0
        imageTransform.localScale = Vector3.zero;
    }

    private void Update()
    {
        if (isGrowing)
        {
            // Incrementar el temporizador
            growTimer += Time.deltaTime;

            // Interpolar la escala desde 0 hasta la escala objetivo
            imageTransform.localScale = Vector3.Lerp(Vector3.zero, targetScale, growTimer / growDuration);

            // Verificar si ha terminado el crecimiento
            if (growTimer >= growDuration)
            {
                imageTransform.localScale = targetScale; // Asegurar la escala final
                isGrowing = false; // Detener el crecimiento
            }
        }
    }
}
