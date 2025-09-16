using Unity.Mathematics;
using UnityEngine;

public class ManipulatorScript : MonoBehaviour
{
    [SerializeField] GameObject warrior;

    WarriorManager manager;

    private void Start()
    {
        manager = FindAnyObjectByType<WarriorManager>();
    }
    public void SpawnWarrior()
    {
        Player player = GetComponentInParent<Player>();
        GameObject go = Instantiate(warrior,player.transform.position,quaternion.identity);
        // Attache la barre de vie
        HealthBarUI bar = UIManager.Instance.CreateHealthBar(go.transform);

        // Linker la barre à l’ennemi
        go.GetComponent<BaseScriptIA>().SetHealthBar(bar);

        manager.allWarriorList.Add(go.GetComponent<BaseScriptIA>());
        go.GetComponent<BaseScriptIA>().ActiveWarrior();
    }

}
