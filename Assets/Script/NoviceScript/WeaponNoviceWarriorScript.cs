using UnityEngine;

public class WeaponNoviceWarriorScript : MonoBehaviour
{
    [SerializeField] private int damage;
    [SerializeField] private Transform posWeapon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        NoviceWarriorScript warrior = GetComponentInParent<NoviceWarriorScript>();
        BaseScriptIA otherWarrior = null;


        if (other.CompareTag("Spawner"))
        {
            Spawner spawner = other.GetComponent<Spawner>();
            Player player = GetComponentInParent<Player>();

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
            Player player = GetComponentInParent<Player>();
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
                default:
                    break;
            }

            if (warrior != null && otherWarrior && otherWarrior.GetIdTeam() != warrior.GetIdTeam() || player != null && otherWarrior.GetIdTeam() != player.GetIdTeam())
            {
                otherWarrior.TakeDamage(damage);

                if (otherWarrior.GetIsDead())
                {
                    if (warrior != null)
                    {
                       // warrior.SetCanUpdateList(false);
                       // warrior.ChangeTarget();
                    }

                    // retri les liste de warrior pour les mettre a jour
                    WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();
                    warriorManager.UpdateList();
                }
            }
        }
        else if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (warrior != null && player.GetIdTeam() != warrior.GetIdTeam())
            {
                player.TakeDamage(damage);
            }

            //warrior.Cost();
            warrior.Score("+");
        }
    }
}
