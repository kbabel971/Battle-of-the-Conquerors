using UnityEngine;

public class PlayerIconMinimap : MonoBehaviour
{
    public RectTransform iconUI;      // L'image du joueur dans la mini-map
    public RectTransform iconParent;  // Le conteneur dans l'UI (même que pour les spawners)
    public float mapSize = 300f;      // Taille visuelle de la mini-map
    public float worldSize = 50f;     // Taille du monde affichée

    private RectTransform rt;
    public Camera minimapCamera;
    Player player;

    void Start()
    {
        rt = iconUI;
        player = FindAnyObjectByType<Player>();
    }

    void Update()
    {
        //float scale = mapSize / worldSize;

        //// Le joueur est au centre ? l'icône doit toujours être au (0,0) relatif au parent
        //rt.anchoredPosition = Vector2.zero;
        if(player)
        {
            Vector2 screenPos = minimapCamera.WorldToViewportPoint(player.transform.position);

            // Convert viewport to canvas coordinates
            Vector2 minimapPos = new Vector2(
                        (screenPos.x - 0.5f) * iconParent.rect.width,
                        (screenPos.y - 0.5f) * iconParent.rect.height
                    );

            rt.GetComponent<RectTransform>().anchoredPosition = minimapPos;
        }
      
    }
}
