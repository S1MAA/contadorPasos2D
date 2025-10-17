using System.Collections;
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Header("UI - Timer")]
    public TMP_Text timerText;        // Texto del temporizador
    public float timeRemaining = 30f; // Tiempo en segundos (configurable en Inspector)
    public bool isCounting = false;   // Indica si el timer está activo

    [Header("Conteo de pasos")]
    public ArduinoReader arduinoReader; // Contador de pasos
    public int targetSteps = 100;       // Pasos objetivo

    [Header("Panels")]
    public GameObject winPanel;         // Panel de victoria
    public GameObject losePanel;        // Panel de derrota

    [Header("UI - Mensajes Finales")]
    public TMP_Text winChileTimeText;   // Texto "A esta velocidad recorrerías Chile en X días" (Win)
    public TMP_Text loseChileTimeText;  // Texto "A esta velocidad recorrerías Chile en X días" (Lose)

    [Header("Audio (opcional)")]
    public AudioSource winSound;        // Audio cuando gana
    public AudioSource loseSound;       // Audio cuando pierde

    [Header("Cálculo de velocidad")]
    [Tooltip("Metros por paso. Si 1 paso ≈ 1 m, deja 1.")]
    public float metersPerStep = 1f;
    [Tooltip("Largo de Chile en metros. Aprox 4.270 km.")]
    public float chileLengthMeters = 4_270_000f;

    private bool gameEnded = false;     // Evita terminar el juego más de una vez
    private float startTimeValue;       // Guarda el tiempo inicial para calcular tiempo usado

    private void Start()
    {
        timerText.text = timeRemaining.ToString("0");
        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(false);
    }

    public void StartTimer()
    {
        if (isCounting || gameEnded) return;

        isCounting = true;
        startTimeValue = timeRemaining;
        StartCoroutine(Countdown());
    }

    private IEnumerator Countdown()
    {
        while (timeRemaining > 0f && !gameEnded)
        {
            if (arduinoReader != null && arduinoReader.stepCount >= targetSteps)
            {
                HandleWin();
                yield break;
            }

            yield return new WaitForSeconds(1f);

            if (gameEnded) yield break;

            timeRemaining = Mathf.Max(0f, timeRemaining - 1f);
            timerText.text = timeRemaining.ToString("0");

            if (arduinoReader != null && arduinoReader.stepCount >= targetSteps)
            {
                HandleWin();
                yield break;
            }
        }

        if (!gameEnded)
        {
            EndGameByTime();
        }
    }

    private void EndGameByTime()
    {
        if (arduinoReader != null && arduinoReader.stepCount >= targetSteps)
            HandleWin();
        else
            HandleLose();
    }

    private void HandleWin()
    {
        if (gameEnded) return;
        gameEnded = true;
        isCounting = false;
        StopAllCoroutines();

        if (arduinoReader != null) arduinoReader.canCountSteps = false;

        int timeUsed = Mathf.Clamp(Mathf.RoundToInt(startTimeValue - timeRemaining), 1, Mathf.RoundToInt(startTimeValue));
        int steps = (arduinoReader != null ? arduinoReader.stepCount : 0);

        if (losePanel) losePanel.SetActive(false);
        if (winPanel) winPanel.SetActive(true);

        string chileMsg = BuildChileEstimateMessage(steps, timeUsed);
        if (winChileTimeText != null) winChileTimeText.text = chileMsg;

        if (winSound != null) winSound.Play();

        Debug.Log($"¡Victoria! {steps} pasos en {timeUsed} segundos. {chileMsg}");
    }

    private void HandleLose()
    {
        if (gameEnded) return;
        gameEnded = true;
        isCounting = false;
        StopAllCoroutines();

        if (arduinoReader != null) arduinoReader.canCountSteps = false;

        int finalTime = Mathf.Max(1, Mathf.RoundToInt(startTimeValue));
        int steps = (arduinoReader != null ? arduinoReader.stepCount : 0);

        if (winPanel) winPanel.SetActive(false);
        if (losePanel) losePanel.SetActive(true);

        string chileMsg = BuildChileEstimateMessage(steps, finalTime);
        if (loseChileTimeText != null) loseChileTimeText.text = chileMsg;

        if (loseSound != null) loseSound.Play();

        Debug.Log($"Fin del juego. {steps} pasos en {finalTime} segundos. {chileMsg}");
    }

    private string BuildChileEstimateMessage(int steps, int seconds)
    {
        if (steps <= 0 || seconds <= 0 || metersPerStep <= 0f || chileLengthMeters <= 0f)
            return "A esta velocidad recorrerías Chile en — días";

        float distanceMeters = steps * metersPerStep;
        float speed = distanceMeters / seconds;

        if (speed <= 0f) return "A esta velocidad recorrerías Chile en — días";

        float timeToCrossSeconds = chileLengthMeters / speed;
        int days = Mathf.CeilToInt(timeToCrossSeconds / 86400f);

        days = Mathf.Max(1, days);

        return $"A esta velocidad recorrerás Chile en {days} días";
    }
}
