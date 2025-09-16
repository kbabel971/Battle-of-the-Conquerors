using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> m_Players = new List<GameObject>();
    [SerializeField] private GameObject novice;

    public Canvas canvasEndScreen;
    public TextMeshProUGUI DefeatText;

    public RawImage PlayerEnergyBallImage;

    private int WeaponID;
    private int gold;
    bool createFile = false;

    private void Awake()
    {
        string path = Application.persistentDataPath + "/PlayerID.txt";

        if (!File.Exists(path))
        {
          //  File.Create(path);
            createFile = true;
           // return;
        }

        if (createFile)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                gold = 0;
                WeaponID = 0;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

        string[] lines = File.ReadAllLines(path);

      gold = int.Parse(lines[0]);
      WeaponID = int.Parse(lines[1]);

      GameObject go =  Instantiate(m_Players[WeaponID],this.transform.position,Quaternion.identity);
      go.GetComponent<Player>().WeaponID = WeaponID;
      go.GetComponent<Player>().gold = gold;
      go.GetComponent<Player>().canvasEndScreen = canvasEndScreen;
      go.GetComponent<Player>().DefeatText = DefeatText;
      go.GetComponent<Player>().PlayerEnergyBallImage = PlayerEnergyBallImage;

        WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();

       go = Instantiate(novice, this.transform.position, Quaternion.identity);
        warriorManager.allWarriorList.Add(go.GetComponent<BaseScriptIA>());
    }

    private void Start()
    {
        
    }
}
