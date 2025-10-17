using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CountdownTimer : MonoBehaviour
{
    [Header("Imágenes del conteo")]
    [Tooltip("Orden: [0]=Intro, [1]=3, [2]=2, [3]=1")]
    public Image[] countdownImages; // Deben ser 4 imágenes

    [Header("Duraciones")]
    [Tooltip("Duración de la PRIMERA imagen (Intro) en segundos")]
    public float firstImageDuration = 1.0f; // Editable en Inspector
    private const float fixedDigitDuration = 1f; // 3,2,1 = 1s cada una

    [Header("UI y lógica de juego")]
    public GameObject gameUI;            // UI del juego que se activará después del conteo
    public ArduinoReader arduinoReader;  // Referencia al contador de pasos
    public GameTimer gameTimer;          // Referencia al temporizador de 30s
    public CanvasGroup blurPanelCanvas;  // CanvasGroup del BlurPanel

    [Header("Audio")]
    [Tooltip("Audio que dice: 'El juego comienza en... 3, 2, 1'")]
    public AudioSource countdownAudio;   // Audio para la cuenta regresiva

    private bool audioPlayed = false;

    private void Awake()
    {
        // Asegura que el audio NO se dispare solo ni en loop
        if (countdownAudio != null)
        {
            countdownAudio.playOnAwake = false;
            countdownAudio.loop = false;
        }
    }

    private void Start()
    {
        // Bloquear conteo al inicio
        if (arduinoReader != null)
            arduinoReader.canCountSteps = false;

        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        // Fade In del blur
        if (blurPanelCanvas != null)
            StartCoroutine(FadeCanvasGroup(blurPanelCanvas, 0f, 1f, 0.5f));

        // Oculta todas las imágenes por seguridad
        if (countdownImages != null)
        {
            foreach (var img in countdownImages)
                if (img != null) img.gameObject.SetActive(false);
        }

        // Validación mínima
        if (countdownImages == null || countdownImages.Length < 4)
        {
            Debug.LogWarning("CountdownTimer: Se requieren 4 imágenes (Intro, 3, 2, 1).");
            yield return new WaitForSeconds(0.5f);
        }
        else
        {
            // 1) Mostrar Intro y reproducir audio UNA sola vez
            if (countdownImages[0] != null)
            {
                countdownImages[0].gameObject.SetActive(true);
                TryPlayAudioOnce(); // <- aquí se dispara el audio solo una vez
                yield return new WaitForSeconds(Mathf.Max(0f, firstImageDuration));
                countdownImages[0].gameObject.SetActive(false);
            }

            // 2) Mostrar 3,2,1 (1s cada una) SIN volver a reproducir el audio
            for (int i = 1; i < 4; i++) // i = 1..3 => 3,2,1
            {
                if (countdownImages[i] != null)
                {
                    countdownImages[i].gameObject.SetActive(true);
                    yield return new WaitForSeconds(fixedDigitDuration);
                    countdownImages[i].gameObject.SetActive(false);
                }
                else
                {
                    // Si falta alguna imagen, mantenemos el timing
                    yield return new WaitForSeconds(fixedDigitDuration);
                }
            }
        }

        // Fade Out del blur
        if (blurPanelCanvas != null)
            StartCoroutine(FadeCanvasGroup(blurPanelCanvas, 1f, 0f, 0.5f));

        // Activar UI del juego
        if (gameUI != null)
            gameUI.SetActive(true);

        // Reiniciar y habilitar conteo de pasos
        if (arduinoReader != null)
        {
            arduinoReader.ResetSteps();
            arduinoReader.canCountSteps = true;
        }

        // Iniciar el temporizador de 30s
        if (gameTimer != null)
            gameTimer.StartTimer();
    }

    private void TryPlayAudioOnce()
    {
        if (countdownAudio == null) return;

        // Si por alguna razón ya estaba sonando (Play On Awake u otro script), no lo dispares de nuevo
        if (!audioPlayed && !countdownAudio.isPlaying)
        {
            countdownAudio.Play();
            audioPlayed = true;
        }
    }

    IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration)
    {
        if (canvasGroup == null || duration <= 0f)
        {
            if (canvasGroup != null) canvasGroup.alpha = endAlpha;
            yield break;
        }

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            yield return null;
        }
        canvasGroup.alpha = endAlpha;
    }
}
