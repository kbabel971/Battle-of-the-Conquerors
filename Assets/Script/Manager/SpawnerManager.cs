using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpawnerManager : MonoBehaviour
{
    private List<Spawner> spawners = new List<Spawner>();
    private List<GameObject> warriorPool = new List<GameObject>();
    private List<BaseScriptIA> warriorPoolScript = new List<BaseScriptIA>();

    [SerializeField] private GameObject[] WarriorCharacterToSpawn;
    [SerializeField] private GameObject[] GeneralCharacterToSpawn;

    private float timer = 15.0f;

    int nbWarriorToSpawn = 100;

    private WarriorManager warriorManager;
    void Start()
    {
        spawners = FindObjectsByType<Spawner>(FindObjectsSortMode.None).ToList();
        warriorManager = FindAnyObjectByType<WarriorManager>();

        Vector3 spawnPosition = new Vector3(0,-100,0);
        GameObject newWarriorPool;


        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < nbWarriorToSpawn; j++)
            {
                int randomSpawnGeneral = Random.Range(0, nbWarriorToSpawn + 1);

                if (randomSpawnGeneral > 10)
                {
                    newWarriorPool = Instantiate(WarriorCharacterToSpawn[i], spawnPosition, Quaternion.identity);
                    warriorPoolScript.Add(newWarriorPool.GetComponent<BaseScriptIA>());
                    warriorManager.allWarriorList.Add(newWarriorPool.GetComponent<BaseScriptIA>());

                    // Attache la barre de vie
                    HealthBarUI bar = UIManager.Instance.CreateHealthBar(newWarriorPool.transform);

                    // Linker la barre à l’ennemi
                    newWarriorPool.GetComponent<BaseScriptIA>().SetHealthBar(bar);
                }
                else
                {
                    newWarriorPool = Instantiate(GeneralCharacterToSpawn[i], spawnPosition, Quaternion.identity);
                    warriorPoolScript.Add(newWarriorPool.GetComponent<BaseScriptIA>());
                    warriorManager.allWarriorList.Add(newWarriorPool.GetComponent<BaseScriptIA>());

                    // Attache la barre de vie
                    HealthBarUI bar = UIManager.Instance.CreateHealthBar(newWarriorPool.transform);

                    // Linker la barre à l’ennemi
                    newWarriorPool.GetComponent<BaseScriptIA>().SetHealthBar(bar);
                }

                warriorPool.Add(newWarriorPool);
            }

        }

        warriorManager.allWarriorList[0].cleanListOtherWarrior();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            int count = spawners.Count;
            int contPool = warriorPool.Count;

            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < contPool; j++)
                {
                    if (spawners[i].GetIdTeam() == warriorPoolScript[j].GetIdTeam() && !warriorPoolScript[j].isActive)
                    {
                        warriorPoolScript[j].isActive = true;
                        warriorPoolScript[j].transform.position = spawners[i].PosToSpawn.transform.position;
                        warriorPoolScript[j].ActiveWarrior();
                        break;
                    }
                }
            }

            timer = 15.0f;
            warriorManager.UpdateList();
        }
    }
}
