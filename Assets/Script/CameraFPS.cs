using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFPS : MonoBehaviour
{
    private GameObject player;
    private Vector3 posFPS;
    private float mouseSpeed = 2f;
    private float cameraVerticalRotation = 0f;

    // Menu
    protected MenuGame menu;

    public List<Obstacle> TreeList = new List<Obstacle>();

    void Start()
    {
        player = FindAnyObjectByType<Player>().gameObject;

        Scene scene = SceneManager.GetActiveScene();

         menu = FindAnyObjectByType<MenuGame>();

        StartCoroutine(ObstacleVisibilityCheck());

        if(TreeList.Count == 0)
        {
            TreeList = FindObjectsByType<Obstacle>(FindObjectsSortMode.None).ToList();
        }

    }

    private void Move()
    {
        posFPS = player.transform.position;
        posFPS.y += 2f;
        posFPS -= player.transform.forward * 4;
        transform.position = posFPS;
    }

    private void MouseMouvement()
    {
        float y = Input.GetAxis("Mouse Y") * mouseSpeed;

        cameraVerticalRotation -= y;
        cameraVerticalRotation = Mathf.Clamp(cameraVerticalRotation, -90, 0);

        transform.localEulerAngles = Vector3.right * cameraVerticalRotation;
    }

    void Update()
    {
        if (menu != null && menu.pause)
        {
            return;
        }

        Move();
        MouseMouvement();
        
    }

    IEnumerator ObstacleVisibilityCheck()
    {
        Camera cam = Camera.main;

        while (true)
        {
            foreach (Obstacle obstacle in TreeList)
            {
                var visibility = obstacle.GetComponent<Obstacle>();

                if (Vector3.Distance(obstacle.transform.position, player.transform.position) < 100)
                {
                    obstacle.gameObject.SetActive(true);
                    visibility.isVisible = true;
                    continue;
                }

                Vector3 viewportPos = cam.WorldToViewportPoint(obstacle.transform.position);
                bool currentlyVisible = viewportPos.z > 0 &&
                                        viewportPos.x > 0 && viewportPos.x < 1 &&
                                        viewportPos.y > 0 && viewportPos.y < 1 &&
                                        Vector3.Distance(obstacle.transform.position, player.transform.position) >= 100 && 
                                        Vector3.Distance(obstacle.transform.position,player.transform.position) <= 200;

               
                if (visibility != null && visibility.isVisible != currentlyVisible)
                {
                    obstacle.gameObject.SetActive(currentlyVisible);
                    visibility.isVisible = currentlyVisible;
                }
            }

            yield return new WaitForSeconds(0.5f); // ou 1.0f si tu veux encore plus léger
        }
    }

}
