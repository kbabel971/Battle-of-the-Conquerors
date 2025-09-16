using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class BossManager : MonoBehaviour
{
    [SerializeField] private GameObject boss;
    [SerializeField] private GameObject bossIcon;
   public List<Spawner> spawnerList = new List<Spawner>();
   WarriorManager warriorManager;
    private bool isActive = false;

    public Canvas canvasEndScreen;
    public TextMeshProUGUI VictoryText;

    //endGame
    public bool endGame = false;

    void Start()
    {
        spawnerList = FindObjectsByType<Spawner>(FindObjectsSortMode.None).ToList();
        warriorManager = FindAnyObjectByType<WarriorManager>();

        for (int i = spawnerList.Count - 1; i >= 0; i--)
        {
            if (spawnerList[i].GetIdTeam() != 2)
            {
                spawnerList.RemoveAt(i);
            }
        }

        StartCoroutine(ActiveBoss());
    }

    IEnumerator ActiveBoss()
    {
        while(true)
        {
            if (!isActive && spawnerList.Count <= 2)
            {
                isActive = true;
               GameObject obj = Instantiate(boss, this.transform.position, Quaternion.identity);

                warriorManager.allWarriorList.Add(obj.GetComponent<BaseScriptIA>());
                // Attache la barre de vie
                HealthBarUI bar = UIManager.Instance.CreateHealthBar(obj.transform);

                // Linker la barre à l’ennemi
                obj.GetComponent<BaseScriptIA>().SetHealthBar(bar);

                bossIcon.SetActive(true);

                obj.GetComponent<WoldoBoss>().canvasEndScreen = canvasEndScreen;
                obj.GetComponent<WoldoBoss>().VictoryText = VictoryText;
            }

            yield return new WaitForSeconds(1f);
        }
       
    }
}
