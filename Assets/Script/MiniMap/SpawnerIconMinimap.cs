using UnityEngine;

public class SpawnerIconMinimap : MonoBehaviour
{
    public RectTransform iconPrefab; // Le prefab d’icône UI
    public Transform player;
    public RectTransform iconParent; // Le conteneur d’icônes dans le Canvas
    public float mapScale = 1f;

    float mapSize; // ou .height si carré
    public float worldSize = 50; // Taille réelle que couvre la mini-map dans le monde

    private RectTransform iconInstance;

    public Camera minimapCamera;
    public RectTransform minimapCanvas;

    void Start()
    {
        mapSize = iconParent.rect.width;
        // Instanciation de l’icône
        iconInstance = Instantiate(iconPrefab, iconParent);

        Spawner spawner = GetComponent<Spawner>();

       player = FindAnyObjectByType<Player>().transform;

        if (spawner.GetIdTeam() == player.GetComponent<Player>().GetIdTeam())
        {
             iconInstance.gameObject.SetActive(false);
        }
        else
        {
             iconInstance.gameObject.SetActive(true);
        }
    }

    void Update()
    {

        Vector3 screenPos = minimapCamera.WorldToViewportPoint(transform.position);

        //// Convert viewport to canvas coordinates
        //Vector2 minimapPos = new Vector2(
        //            (screenPos.x - 0.5f) * iconParent.rect.width,
        //            (screenPos.y - 0.5f) * iconParent.rect.height
        //        );

        //iconInstance.GetComponent<RectTransform>().anchoredPosition = minimapPos;

        bool isInView = screenPos.z > 0 &&
                        screenPos.x >= 0 && screenPos.x <= 1 &&
                        screenPos.y >= 0 && screenPos.y <= 1;

        if (isInView)
        {
            Vector2 minimapPos = new Vector2(
                (screenPos.x - 0.5f) * iconParent.rect.width,
                (screenPos.y - 0.5f) * iconParent.rect.height
            );

            iconInstance.GetComponent<RectTransform>().anchoredPosition = minimapPos;
            iconInstance.gameObject.SetActive(true);
        }
        else
        {
            iconInstance.gameObject.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        Spawner spawner = GetComponent<Spawner>();

        if (player != null && spawner.GetIdTeam() == player.GetComponent<Player>().GetIdTeam())
        {
            iconInstance.gameObject.SetActive(false);
        }
        else
        {
            iconInstance.gameObject.SetActive(true);
        }
    }
}
