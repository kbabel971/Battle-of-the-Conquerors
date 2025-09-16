using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Spawner : MonoBehaviour
{
    [SerializeField] private int IdTeam;
    [SerializeField] private GameObject[] WarriorCharacterToSpawn;
    [SerializeField] private GameObject[] GeneralCharacterToSpawn;
    [SerializeField] public GameObject PosToSpawn;
    [SerializeField] public GameObject TentObject;

    [SerializeField] private List<Material> materials;

    // UI healthBar
    [SerializeField] protected Canvas canvasHealtBar;
    [SerializeField] protected Image HealtBar;
    private float valueHealth = 0;

    //private int MaxSpawn = 10;
    private int life = 100;
    private int maxLife;

    private float TimeToSpawn = /*15f*/ 5f;

    private List<GameObject> spawnList = new List<GameObject>();

    private int indexTypeChara;

    // Menu
    protected MenuGame menu;

    // BossManager
    BossManager bossManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        indexTypeChara = IdTeam;
        maxLife = life;
        UpdateUI();
        bossManager = FindAnyObjectByType<BossManager>();

        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "SampleScene")
        {
            menu = FindAnyObjectByType<MenuGame>();
        }
    }

    private void UpdateHealthBar(float value)
    {
        Vector3 scale = HealtBar.rectTransform.localScale;

        float health = life / (float)maxLife * 5;

        valueHealth = (HealtBar.rectTransform.localScale.x - health) / 2;

        // modification scale

        scale.x = health;

        if (scale.x <= 0)
        {
            scale.x = 0;
        }

        HealtBar.rectTransform.localScale = scale;

        // modification position
        Vector3 position = HealtBar.rectTransform.localPosition;

        if (life == maxLife)
        {
            position.x = 0;
        }
        else
        {
            position.x += valueHealth;
        }

        HealtBar.rectTransform.localPosition = position;

    }

    protected void UpdateUI()
    {
        Vector3 pos = transform.position;

        pos.y += 4;
        canvasHealtBar.transform.position = pos;

    }

    public void TakeDamage(int damage)
    {
        life -= damage;
        UpdateHealthBar(damage);
    }

    public int GetIdTeam()
    {
        return IdTeam;
    }

    public void SetIdTeam(int _IDTeam)
    {
        IdTeam = _IDTeam;

        if(_IDTeam == 2)
        {
            bossManager.spawnerList.Add(this);
        }
        else
        {
            for (int i = bossManager.spawnerList.Count - 1; i >= 0; i--)
            {
               if( bossManager.spawnerList[i] == this)
                {
                    bossManager.spawnerList.RemoveAt(i);
                }
            }
        }
    }

    public int GetLife()
    {
        return life;
    }

    public void SetLife(int _life)
    {
        life = _life;
        UpdateHealthBar(_life);
    }

    public void SetMaterialTeam()
    {
        MeshRenderer meshRenderer = TentObject.GetComponent<MeshRenderer>();
        Material[] mats = meshRenderer.materials; // On récupère une copie du tableau

        if (IdTeam == 1)
        {
            mats[1] = materials[1];
        }
        else if (IdTeam == 2)
        {
            mats[1] = materials[0];
        }

        meshRenderer.materials = mats; // On réassigne le tableau modifié
    }

    private void Spawn()
    {
        TimeToSpawn -= Time.deltaTime;
        WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();

        if (TimeToSpawn < 0)
        {
            // update des team apres destruction
            indexTypeChara = IdTeam;

            int randomSpawnGeneral = Random.Range(0, 20);

            if (randomSpawnGeneral <= 0)
            {
                GameObject obj = Instantiate(GeneralCharacterToSpawn[indexTypeChara], PosToSpawn.transform.position, transform.rotation);
                spawnList.Add(obj);

                if(IdTeam == 1)
                {
                    warriorManager.warriorListT1.Add(obj.GetComponent<BaseScriptIA>());
                }
                else
                {
                    warriorManager.warriorListT2.Add(obj.GetComponent<BaseScriptIA>());
                }

                warriorManager.allWarriorList.Add(obj.GetComponent<BaseScriptIA>());

                // Attache la barre de vie
                 HealthBarUI bar = UIManager.Instance.CreateHealthBar(obj.transform);

                // Linker la barre à l’ennemi
                obj.GetComponent<BaseScriptIA>().SetHealthBar(bar);

            }
            else
            {
                GameObject obj = Instantiate(WarriorCharacterToSpawn[indexTypeChara], PosToSpawn.transform.position, transform.rotation);
                spawnList.Add(obj);

                if (IdTeam == 1)
                {
                    warriorManager.warriorListT1.Add(obj.GetComponent<BaseScriptIA>());
                }
                else
                {
                    warriorManager.warriorListT2.Add(obj.GetComponent<BaseScriptIA>());
                }

                warriorManager.allWarriorList.Add(obj.GetComponent<BaseScriptIA>());

                // Attache la barre de vie
                HealthBarUI bar = UIManager.Instance.CreateHealthBar(obj.transform);

                // Linker la barre à l’ennemi
                obj.GetComponent<BaseScriptIA>().SetHealthBar(bar);
            }


            TimeToSpawn = 15f;


        //    warriorManager.UpdateList("Warrior");
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (menu != null && menu.pause)
        {
            return;
        }


        if (WarriorCharacterToSpawn != null && PosToSpawn != null)
        {
           // Spawn();
        }

    }
}
