using UnityEngine;

public class auraWin : MonoBehaviour
{
    [SerializeField] private RectTransform imageTransform;
    [SerializeField] private float growDuration = 1f;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float scaleAmount = 0.2f;
    [SerializeField] private float rotationSpeed = 50f;

    private Vector3 targetScale;
    private float growTimer = 0f;
    private bool isGrowing = true;

    private void Start()
    {
        if (imageTransform == null)
        {
            Debug.LogError("La referencia a la imagen no está asignada en el Inspector.");
            return;
        }

        targetScale = imageTransform.localScale;
        imageTransform.localScale = targetScale * 0.1f;
    }

    private void Update()
    {
        if (imageTransform == null) return;

        if (isGrowing)
        {
            growTimer += Time.deltaTime;
            imageTransform.localScale = Vector3.Lerp(targetScale * 0.1f, targetScale, growTimer / growDuration);

            if (growTimer >= growDuration)
                isGrowing = false;
        }
        else
        {
            float scale = 1 + Mathf.Sin(Time.time * pulseSpeed) * scaleAmount;
            imageTransform.localScale = targetScale * scale;
            imageTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }
    }
}
