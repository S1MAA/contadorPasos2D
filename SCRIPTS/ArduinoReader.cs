using System.IO.Ports;
using UnityEngine;
using TMPro;

public class ArduinoReader : MonoBehaviour
{
    public TMP_Text stepCounterText;  // UI para mostrar los pasos
    private SerialPort serialPort;
    public string portName = "COM7";
    public int baudRate = 9600;
    public bool canCountSteps = false; // Se activa cuando termina el timer
    public int stepCount = 0; // Contador independiente de pasos
    public AudioSource stepSound; // **Audio para cada paso**

    private void Start()
    {
        serialPort = new SerialPort(portName, baudRate);
        try
        {
            serialPort.Open();
            serialPort.ReadTimeout = 100;
            Debug.Log("Conexión serial abierta en " + portName);
        }
        catch (System.Exception e)
        {
            Debug.LogError("No se pudo abrir la conexión serial: " + e.Message);
        }
    }

    private void Update()
    {
        if (serialPort != null && serialPort.IsOpen && serialPort.BytesToRead > 0)
        {
            try
            {
                string data = serialPort.ReadLine();

                if (canCountSteps) // **Solo empezar a contar después del timer**
                {
                    stepCount++; // **Aumenta el contador de pasos**
                    stepCounterText.text = stepCount.ToString(); // Mostrar número en UI
                    
                    // **Reproducir el sonido**
                    if (stepSound != null)
                    {
                        stepSound.Play();
                    }
                }

                Debug.Log("Datos recibidos: " + data);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Error leyendo datos: " + e.Message);
            }
        }
    }

    public void ResetSteps()
    {
        stepCount = 0; // Reiniciar el contador de pasos
        stepCounterText.text = "0"; // Asegurar que la UI muestre 0
    }

    private void OnApplicationQuit()
    {
        if (serialPort != null && serialPort.IsOpen)
        {
            serialPort.Close();
            Debug.Log("Conexión serial cerrada.");
        }
    }
}
