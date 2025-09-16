using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LearningMachine : MonoBehaviour
{
    private Types typeWarrior;

    private BaseScriptIA warrior;
    private TesrArbrededecision tree;

    // regarder pour quand le joueur lance une attaque
    private float timerTargetAttack;
    public bool targetHasAttack;

    private float[] distanceList = new float[10];
    private float[] attackRateList = new float[10];
    private float[] counterAttackRateList = new float[10];

    public bool endAttack;

    // regarder pour quand le warrior a lancer une attaque
    public bool WarriorAttaque;
    private float timerCounterAttackRate = 0;

    void Start()
    {
        WarriorType warriorType = GetComponent<WarriorType>();

        typeWarrior = warriorType.Type;

        switch (typeWarrior)
        {
            case Types.Warrior:
                warrior = GetComponent<Warrior>();
                break;
            case Types.General:
                warrior = GetComponent<General>();
                break;
            default:
                break;
        }

        tree = GetComponent<TesrArbrededecision>();

    }

    // recupere la distance moyenne entre le l'ia et la target pour savoir si il reste le plus souvent proche ou eloigner
    private void GetAverageDistance()
    {
        if (warrior.GetTarget() != null)
        {
            float distance = Vector3.Distance(warrior.GetTarget().transform.position, transform.position);
            float averageDistance = 0;
            int nbDistance = 0;

            for (int i = 0; i < distanceList.Length; i++)
            {
                averageDistance += distanceList[i];
                nbDistance++;

                if (distanceList[i] == 0)
                {
                    distanceList[i] = distance;
                    break;
                }
            }

            averageDistance /= nbDistance;

            // attribution des point au noeud
            if (averageDistance <= 2f)
            {
                // +2 pour lancer une attaque
                tree.GiveLeafPoint(0, 2);
                // +1  une esquive
                tree.GiveLeafPoint(2, 1);
            }
            else if (averageDistance > 2f)
            {
                // +1 pour avancer vers la target
                tree.GiveLeafPoint(1, 1);
            }
        }
    }

    // recupere la cadence d'attaque de la target
    private void GetAverageAttackRate()
    {
        float averageAttackRate = 0;
        int nbInfoRate = 0;

        for (int i = 0; i < attackRateList.Length; i++)
        {
            averageAttackRate += attackRateList[i];
            nbInfoRate++;

            if (attackRateList[i] == 0)
            {
                break;
            }
        }

        averageAttackRate /= nbInfoRate;

        // attribution des point au noeud
        if (averageAttackRate <= 3f)
        {
            // +1 pour une esquive
            tree.GiveLeafPoint(2, 1);
        }
        else if (averageAttackRate > 3f)
        {
            // +1 pour une attaque
            tree.GiveLeafPoint(0, 1);
        }
    }

    public void SetTimeAttack(float time)
    {
        for (int i = 0; i < attackRateList.Length; i++)
        {
            if (attackRateList[i] == 0)
            {
                attackRateList[i] = time;
                break;
            }
        }
    }

    private void GetAverageCounterAttackRate()
    {
        if (warrior.GetTarget() != null)
        {
            float averageCounterAttackRate = 0;
            int nbInfoRate = 0;

            for (int i = 0; i < counterAttackRateList.Length; i++)
            {
                averageCounterAttackRate += counterAttackRateList[i];
                nbInfoRate++;

                if (counterAttackRateList[i] == 0)
                {
                    break;
                }
            }

            averageCounterAttackRate /= nbInfoRate;

            // attribution des point au noeud
            if (averageCounterAttackRate <= 1f)
            {
                // +1 pour une esquive
                tree.GiveLeafPoint(2, 1);
            }
            else if (averageCounterAttackRate > 1f)
            {
                // +1 pour une attaque
                tree.GiveLeafPoint(0, 1);
            }
        }
    }

    public void SetTimeCounterAttack(float time)
    {
        for (int i = 0; i < counterAttackRateList.Length; i++)
        {
            if (counterAttackRateList[i] == 0)
            {
                counterAttackRateList[i] = time;
                break;
            }
        }
    }

    private void GetInfoNumericaladvantage()
    {
        List<Warrior> allWarriors = FindObjectsByType<Warrior>(FindObjectsSortMode.None).ToList();

        int teammate = 0;
        int opponent = 0;

        foreach (var warriors in allWarriors)
        {
            if (Vector3.Distance(warrior.transform.position, warriors.transform.position) <= 5)
            {
                if (warriors.GetIdTeam() == warrior.GetIdTeam())
                {
                    teammate++;
                }
                else
                {
                    opponent++;
                }
            }
        }

        if (teammate > opponent)
        {
            // +1 pour lancer une attaque et move
            tree.GiveLeafPoint(0, 1);
            tree.GiveLeafPoint(1, 1);
        }

    }

    private void GetLifeTargetInfo()
    {
        if (warrior.GetTarget() != null && warrior.GetTarget().CompareTag("Warrior"))
        {
            if (warrior.GetTarget() != null && warrior.GetTarget().GetComponent<BaseScriptIA>().GetLife() <= 30)
            {
                // +2 pour lancer une attaque
                tree.GiveLeafPoint(0, 2);
                // +1  move
                tree.GiveLeafPoint(1, 1);
            }
        }
        else if (warrior.GetTarget() != null && warrior.GetTarget().CompareTag("Player"))
        {
            if (warrior.GetTarget() != null && warrior.GetTarget().GetComponent<Player>().GetLife() <= 30)
            {
                // +2 pour lancer une attaque
                tree.GiveLeafPoint(0, 2);
                // +1  move
                tree.GiveLeafPoint(1, 1);
            }
        }
    }

    public void GetInformation()
    {
        GetAverageDistance();
        GetAverageAttackRate();
        GetAverageCounterAttackRate();
        GetInfoNumericaladvantage();
        GetLifeTargetInfo();

        // +1 pour toute les feuilles
        for (int i = 0; i < tree.GetRootNode().childrenList.Count; i++)
        {
            tree.GiveLeafPoint(i, 1);
        }
    }

    private void UpdateCounterAttackInfo()
    {
        if (warrior.GetTarget() != null)
        {
            if (warrior.GetTarget().GetComponent<BaseScriptIA>() != null)
            {
                if (endAttack && !WarriorAttaque)
                {
                    WarriorAttaque = true;
                }

                if (WarriorAttaque)
                {
                    timerCounterAttackRate += Time.deltaTime;
                }

                Types targetType = warrior.GetTarget().GetComponent<WarriorType>().Type;

                bool targetBoolAttack = false;

                switch (targetType)
                {
                    case Types.General:

                        targetBoolAttack = warrior.GetTarget().GetComponent<General>().GetBoolAttack();

                        break;
                    case Types.Warrior:

                        targetBoolAttack = warrior.GetTarget().GetComponent<Warrior>().GetBoolAttack();

                        break;
                    default:
                        break;
                }

                if (WarriorAttaque && targetBoolAttack)
                {
                    WarriorAttaque = false;
                    endAttack = false;
                    SetTimeCounterAttack(timerCounterAttackRate);
                    timerCounterAttackRate = 0;
                }


            }
            else if (warrior.GetTarget().GetComponent<Player>() != null)
            {
                if (endAttack && !WarriorAttaque)
                {
                    WarriorAttaque = true;
                }

                if (WarriorAttaque)
                {
                    timerCounterAttackRate += Time.deltaTime;
                }

                if (WarriorAttaque && warrior.GetTarget().GetComponent<Player>().GetBoolAttack())
                {
                    WarriorAttaque = false;
                    endAttack = false;
                    SetTimeCounterAttack(timerCounterAttackRate);
                    timerCounterAttackRate = 0;
                }
            }
        }
    }

    private void UpdateTargetAttackInfo()
    {
        if (warrior.GetTarget() != null)
        {
            if (warrior.GetTarget().GetComponent<BaseScriptIA>() != null)
            {
                Types targetType = warrior.GetTarget().GetComponent<WarriorType>().Type;

                bool targetBoolAttack = false;

                switch (targetType)
                {
                    case Types.General:

                        targetBoolAttack = warrior.GetTarget().GetComponent<General>().GetBoolAttack();

                        break;
                    case Types.Warrior:

                        targetBoolAttack = warrior.GetTarget().GetComponent<Warrior>().GetBoolAttack();

                        break;
                    default:
                        break;
                }

                // la cible lance une attaque
                if (targetBoolAttack && !targetHasAttack)
                {
                    targetHasAttack = true;
                }

                // lancement du timer
                if (targetHasAttack)
                {
                    timerTargetAttack += Time.deltaTime;
                }

                // recupération du temps
                if (targetHasAttack && warrior.GetTarget().GetComponent<BaseScriptIA>().GetBoolEndAttack())
                {
                    SetTimeAttack(timerTargetAttack);
                    timerTargetAttack = 0;
                    targetHasAttack = false;
                }
            }
            else if (warrior.GetTarget().GetComponent<Player>() != null)
            {
                if (warrior.GetTarget().GetComponent<Player>().GetBoolAttack() && !targetHasAttack)
                {
                    targetHasAttack = true;
                }

                if (targetHasAttack)
                {
                    timerTargetAttack += Time.deltaTime;
                }

                if (targetHasAttack && warrior.GetTarget().GetComponent<Player>().GetBoolEndAttack())
                {
                    targetHasAttack = false;
                    SetTimeAttack(timerTargetAttack);
                    timerTargetAttack = 0;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateTargetAttackInfo();
        UpdateCounterAttackInfo();
    }
}
