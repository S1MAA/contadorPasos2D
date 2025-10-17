using UnityEngine;
using UnityEngine.SceneManagement; // Para reiniciar la escena

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject menuPausa; // Panel del menú de pausa

    private bool juegoPausado = false;

    private void Start()
    {
        Time.timeScale = 1f; // El juego empieza en tiempo normal
        menuPausa.SetActive(false); // Ocultar el menú de pausa al iniciar
    }

    private void Update()
    {
        // Detectar la tecla ESC o un botón para pausar el juego
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        Time.timeScale = 0f; // Pausar el juego
        juegoPausado = true;
        menuPausa.SetActive(true); // Mostrar menú de pausa
    }

    public void Reanudar()
    {
        Time.timeScale = 1f; // Reanudar el juego
        juegoPausado = false;
        menuPausa.SetActive(false); // Ocultar menú de pausa
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f; // Restablecer el tiempo antes de reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Recargar la escena actual
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); // Cerrar la aplicación
    }
}
