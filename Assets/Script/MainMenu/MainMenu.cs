using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Start()
    {
        Application.targetFrameRate = 60;
        Cursor.visible = true; // Cache le curseur
        Cursor.lockState = CursorLockMode.None; // Verrouille le curseur au centre de l'écran
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void Inventory()
    {
        SceneManager.LoadScene(2);
    }

    public void Shop()
    {
        SceneManager.LoadScene(3);
    }

    public void Training()
    {
        SceneManager.LoadScene(4);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
