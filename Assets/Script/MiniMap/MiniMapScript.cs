using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MiniMapScript : MonoBehaviour
{
    private Player player;
    void Start()
    {
        player = FindAnyObjectByType<Player>();
    }

    private void LateUpdate()
    {
        //Vector3 newPos = player.transform.position;
        //newPos.y = transform.position.y; // Garde la hauteur de la caméra
        //transform.position = newPos;
    }
}
