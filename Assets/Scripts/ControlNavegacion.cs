using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlNavegacion : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("NombreDeLaEscena"); // Cambia "NombreDeLaEscena" por tu escena de juego
    }

    public void Opciones()
    {
        Debug.Log("Abrir opciones"); // Aquí podrías activar un panel de opciones
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();
    }
}
