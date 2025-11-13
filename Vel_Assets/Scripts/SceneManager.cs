using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Para usar TMP_InputField

public class SceneChanger : MonoBehaviour
{
    [Header("System")]
    [SerializeField] private TMP_InputField inputField; // Campo de texto de TextMeshPro

    // 🔹 Cargar la escena del menú inicial
    public void LoadStartMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }

    // 🔹 Cargar la escena del juego principal (solo si el campo no está vacío)
    public void LoadGame()
    {
        if (inputField != null && !string.IsNullOrWhiteSpace(inputField.text))
        {
            string playerName = inputField.text.Trim();
            Debug.Log("Iniciando juego como: " + playerName);

            // Si quieres conservar el nombre para otras escenas:
            PlayerPrefs.SetString("PlayerName", playerName);

            SceneManager.LoadScene("Game");
        }
        else
        {
            Debug.LogWarning("⚠️ Ingresa un nombre antes de continuar.");
            // Aquí podrías mostrar un mensaje visual en pantalla si quieres
        }
    }

    // 🔹 Cargar la escena del menú final
    public void LoadEndMenu()
    {
        SceneManager.LoadScene("EndMenu");
    }

    // 🔹 Salir del juego (solo funciona en build)
    public void QuitGame()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}
