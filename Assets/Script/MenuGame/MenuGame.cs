using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuGame : MonoBehaviour
{
    [SerializeField] private Canvas canvasMenu;
    public bool pause = false;

    public void Resume()
    {
        pause = false;
        canvasMenu.gameObject.SetActive(false);
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape) && !pause)
        {
            canvasMenu.gameObject.SetActive(true);
            pause = true;
        }
    }
}
