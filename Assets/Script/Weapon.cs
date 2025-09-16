using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private int gold;
    [SerializeField] private Transform posWeapon;
    public int ID;

    void Start()
    {
        Player player = GetComponentInParent<Player>();

        if (player != null)
        {
            posWeapon = player.PosHand;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        BaseScriptIA warrior = null;
        BaseScriptIA otherWarrior = null;
        WarriorType warriorType;

        if (gameObject.GetComponentInParent<BaseScriptIA>() != null)
        {
            Types typeWarrior;

            warriorType = GetComponentInParent<WarriorType>();

            typeWarrior = warriorType.Type;

            switch (typeWarrior)
            {
                case Types.Warrior:
                    warrior = GetComponentInParent<Warrior>();
                    break;
                case Types.General:
                    warrior = GetComponentInParent<General>();
                    break;
                case Types.Boss:
                    warrior = GetComponentInParent<WoldoBoss>();
                    break;
                case Types.NoviceWarrior:
                    warrior = GetComponentInParent<NoviceWarriorScript>();
                    break;
                default:
                    break;
            }
        }

        Player player = GetComponentInParent<Player>();

        if (warrior != null)
        {
            for (int i = 0; i < warrior.objTouchByWeapon.Count; i++)
            {
                if (other.gameObject == warrior.objTouchByWeapon[i])
                {
                    return;
                }
            }

            warrior.objTouchByWeapon.Add(other.gameObject);
        }
        else if (player != null)
        {
            for (int i = 0; i < player.objTouchByWeapon.Count; i++)
            {
                if (other.gameObject == player.objTouchByWeapon[i])
                {
                    return;
                }
            }

            player.objTouchByWeapon.Add(other.gameObject);
        }
      

       

        if (other.CompareTag("Spawner"))
        {
            Spawner spawner = other.GetComponent<Spawner>();

            int newIdTeam = 0;

            if (warrior != null && warrior.GetIdTeam() != spawner.GetIdTeam() || player != null && player.GetIdTeam() != spawner.GetIdTeam())
            {
                spawner.TakeDamage(damage);

                if (spawner.GetLife() < 0)
                {
                    // fait le changement d'equipe du spawner quand il est detruit
                    spawner.SetMaterialTeam();

                    if (warrior != null)
                    {
                        newIdTeam = warrior.GetIdTeam();
                    }
                    else if (player != null)
                    {
                        newIdTeam = player.GetIdTeam();
                    }

                    spawner.SetIdTeam(newIdTeam);
                    spawner.SetLife(100);

                    // retri les liste de spawner pour les mettre a jour
                    WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();
                    warriorManager.UpdateList();

                    // modifie la cible du warrior
                    if (warrior != null)
                    {
                       // warrior.ChangeTarget();
                    }
                }
            }


        }
        else if (other.CompareTag("Warrior"))
        {
            Types otherTypeWarrior;

            WarriorType otherWarriorType = other.GetComponent<WarriorType>();

            otherTypeWarrior = otherWarriorType.Type;

            switch (otherTypeWarrior)
            {
                case Types.Warrior:
                    otherWarrior = other.GetComponent<Warrior>();
                    break;
                case Types.General:
                    otherWarrior = other.GetComponent<General>();
                    break;
                case Types.Boss:
                    otherWarrior = other.GetComponent<WoldoBoss>();
                    break;
                default:
                    break;
            }

            if (warrior != null && otherWarrior != null &&  otherWarrior.GetIdTeam() != warrior.GetIdTeam() || player != null && otherWarrior.GetIdTeam() != player.GetIdTeam())
            {
                otherWarrior.TakeDamage(damage);

                if (player && player.explodeOpponent)
                {
                    Vector3 pos = otherWarrior.transform.position;
                    otherWarrior.SetPosAfterBlast(pos);

                    otherWarrior.SetState(BaseScriptIA.State.Explode);
                }

                if (otherWarrior.GetLife() <= 0)
                {
                    ManipulatorScript ManipulatorSword = GetComponent<ManipulatorScript>();

                    if(ManipulatorSword != null)
                    {
                        ManipulatorSword.SpawnWarrior();
                    }

                    if (warrior != null)
                    {
                        warrior.SetCanUpdateList(false);
                       // warrior.ChangeTarget();
                    }

                    if (player != null)
                    {
                        player.GiveGold(gold);
                    }

                    // retri les liste de warrior pour les mettre a jour
                    WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();
                    warriorManager.UpdateList();
                }
            }
        }
        else if (other.CompareTag("Player"))
        {
            Player playerother = other.GetComponent<Player>();

            if (warrior != null && playerother.GetIdTeam() != warrior.GetIdTeam())
            {
                playerother.TakeDamage(damage);

                //if (player.GetIsDead())
                //{
                //    if (warrior != null)
                //    {
                //        warrior.SetCanUpdateList(false);
                //        warrior.ChangeTarget();
                //    }

                //    // retri les liste de warrior pour les mettre a jour
                //    WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();
                //    warriorManager.UpdateList("Warrior");
                //}
            }
        }
        else if (other.CompareTag("NoviceWarrior"))
        {
            NoviceWarriorScript noviceWarrior = other.GetComponent<NoviceWarriorScript>();

            if (warrior && noviceWarrior.GetIdTeam() != warrior.GetIdTeam())
            {
                noviceWarrior.TakeDamage(damage);
            }

           
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        BaseScriptIA warrior = null;
        WarriorType warriorType;

        Types typeWarrior;

        warriorType = GetComponentInParent<WarriorType>();

        typeWarrior = warriorType.Type;

        switch (typeWarrior)
        {
            case Types.Warrior:
                warrior = GetComponentInParent<Warrior>();
                break;
            case Types.General:
                warrior = GetComponentInParent<General>();
                break;
            case Types.Boss:
                warrior = GetComponentInParent<WoldoBoss>();
                break;
            default:
                break;
        }

        Player player = GetComponentInParent<Player>();


        if (collision.gameObject.CompareTag("Spawner"))
        {
            Spawner spawner = collision.gameObject.GetComponent<Spawner>();

            int newIdTeam = 0;

            if (warrior != null && warrior.GetIdTeam() != spawner.GetIdTeam() || player != null && player.GetIdTeam() != spawner.GetIdTeam())
            {
                spawner.TakeDamage(damage);

                if (spawner.GetLife() < 0)
                {
                    // fait le changement d'equipe du spawner quand il est detruit
                    spawner.SetMaterialTeam();

                    if (warrior != null)
                    {
                        newIdTeam = warrior.GetIdTeam();
                    }
                    else if (player != null)
                    {
                        newIdTeam = player.GetIdTeam();
                    }

                    spawner.SetIdTeam(newIdTeam);
                    spawner.SetLife(100);

                    // retri les liste de spawner pour les mettre a jour
                    WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();
                    warriorManager.UpdateList();

                    // modifie la cible du warrior
                    if (warrior != null)
                    {
                        // warrior.ChangeTarget();
                    }
                }
            }


        }
        else if (collision.gameObject.CompareTag("Player"))
        {

            Player playerother = collision.gameObject.GetComponent<Player>();

            if (warrior != null && playerother.GetIdTeam() != warrior.GetIdTeam())
            {
                playerother.TakeDamage(damage);
            }
        }
    }


}
