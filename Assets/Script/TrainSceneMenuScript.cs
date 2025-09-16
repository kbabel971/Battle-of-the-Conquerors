using UnityEngine;
using UnityEngine.SceneManagement;

public class TrainSceneMenuScript : MonoBehaviour
{
   [SerializeField] private Canvas canvas;

    public void ResumeTrain()
    {
        canvas.gameObject.SetActive(false);
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && !canvas.isActiveAndEnabled)
        {
             canvas.gameObject.SetActive(true);
        }
    }
}
