using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public GameObject menu;
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    public void LoadGame()
    {
        Time.timeScale = 1f; // Assicurati che il tempo scorra
        SceneManager.LoadScene("ElenaVillani_Esonero2026 1");
        if (menu != null) menu.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit!");
    }

    // Carica il menu principale
    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Ripristina il tempo prima di cambiare scena
        SceneManager.LoadScene("Menu");
    }

    // Gestisce il Respawn
    public void RespawnPlayer()
    {
        Time.timeScale = 1f; // Fa ripartire il gioco

        // Cerchiamo PlayerController (nome corretto della tua classe)
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();

        if (player != null)
        {
            player.Respawn(); // Chiama la funzione di respawn nel player
        }

        if (defeatPanel != null) defeatPanel.SetActive(false);
    }
}