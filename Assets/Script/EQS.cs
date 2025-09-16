using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

public class InfoEQS
{
    public Vector3 position;
    public int score;
}
public class EQS : MonoBehaviour
{
    private Types typeWarrior;
   // public GameObject test;

    [SerializeField] private int nbEQS = 11;

    private List<GameObject> debugSphereList = new List<GameObject>();

    [SerializeField] private GameObject debugSphere;

    private List<InfoEQS> EQSList = new List<InfoEQS>();

    // recupere les obstacle sur la map
    private List<Obstacle> objObstacleList = new List<Obstacle>();

    // pour recuperer un script selon le type de l'ia
    private BaseScriptIA warrior;

    private List<int> SortValueList = new List<int>()
    { -1,-1,-1};

    private Vector3 startPosSquare = new Vector3();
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
            case Types.NoviceWarrior:
                warrior = GetComponent<NoviceWarriorScript>();
                break;
            case Types.Boss:
                warrior = GetComponent<WoldoBoss>();
                break;
            default:
                break;
        }

        objObstacleList = FindObjectsByType<Obstacle>(FindObjectsSortMode.None).ToList();
    }

    private void InitPosSquare()
    {
        RaycastHit hit;

        if (debugSphereList.Count != 0)
        {
            debugSphereList.Clear();
        }

        startPosSquare.x = warrior.transform.position.x - (nbEQS/2);
        startPosSquare.z = warrior.transform.position.z + (nbEQS/2);
        startPosSquare.y = warrior.transform.position.y + 30;

        for (int i = 0; i < nbEQS; i++)
        {
            for (int j = 0; j < nbEQS; j++)
            {
                // position d'initialisation
                Vector3 newPos = new Vector3(startPosSquare.x + i, startPosSquare.y, startPosSquare.z - j);

                if (Physics.Raycast(newPos, Vector3.down, out hit, 50))
                {
                    newPos.y = hit.point.y + 1.0f;

                    if(!hit.transform.gameObject.CompareTag("Terrain"))
                    {
                        continue;
                    }
                }

                debugSphereList.Add(Instantiate(debugSphere, newPos, Quaternion.identity));

                InfoEQS newInfoEQS = new InfoEQS();
                newInfoEQS.position = newPos;
                newInfoEQS.score = 0;

                EQSList.Add(newInfoEQS);
            }
        }
    }

    private void PosInSlope()
    {
        RaycastHit[] hits;
        bool seeTarget;

        for (int i = 0;i < EQSList.Count;i++) 
        {
            seeTarget = false;

            if (EQSList[i].position.y < warrior.GetTarget().transform.position.y)
            {
                Vector3 rayCastDirection = warrior.GetTarget().transform.position - EQSList[i].position;

                hits = Physics.RaycastAll(EQSList[i].position, rayCastDirection, 5);

                for (int j = 0;j < hits.Count();j++)
                {
                    if (hits[j].transform.gameObject.CompareTag("Player"))
                    {
                        seeTarget = true;
                    }
                }

                if(seeTarget)
                {
                    continue;
                }
              
                EQSList[i].score += 2;
            }
        }
    }

    private void PosBehindTarget(int i)
    {
        Vector3 direction = EQSList[i].position - warrior.GetTarget().transform.position;
        direction.Normalize();

        if (Vector3.Dot(direction, warrior.GetTarget().transform.forward) <= -0.5f)
        {
            if (Vector3.Distance(EQSList[i].position, warrior.GetTarget().transform.position) >= warrior.GetDistanceAttack() - 1)
            {
                EQSList[i].score += 1;
            }

        }
    }

    private void AttackAfterDodge(int i)
    {
        if(typeWarrior == Types.NoviceWarrior || typeWarrior == Types.Boss)
        {
            PosBehindTarget(i);
        }
        // regarde si il fait une attque apres l esquive
        else if (warrior.tree.GetRootNode().childrenList[0].point >= warrior.tree.GetRootNode().childrenList[1].point &&
              warrior.tree.GetRootNode().childrenList[0].point >= warrior.tree.GetRootNode().childrenList[2].point)
        {
            PosBehindTarget(i);
        }
    }

    private void PosMoveAway(int i)
    {
        // position éloigner
        Vector3 direction = EQSList[i].position - warrior.GetTarget().transform.position;
        direction.Normalize();

        if (Vector3.Dot(direction, warrior.GetTarget().transform.forward) > 0.5f)
        {
            if (Vector3.Distance(EQSList[i].position, warrior.GetTarget().transform.position) >= 5)
            {
                EQSList[i].score += 1;
            }
        }
    }

    private void MoveAfterDodge(int i)
    {
        if (typeWarrior != Types.NoviceWarrior && typeWarrior != Types.Boss &&
            warrior.tree.GetRootNode().childrenList[1].point > warrior.tree.GetRootNode().childrenList[0].point &&
              warrior.tree.GetRootNode().childrenList[1].point >= warrior.tree.GetRootNode().childrenList[2].point)
        {
            PosMoveAway(i);
        }
        else if(typeWarrior == Types.NoviceWarrior && warrior.GetState() == BaseScriptIA.State.AttackDistance || typeWarrior == Types.Boss && warrior.GetState() == BaseScriptIA.State.AttackDistance)
        {
            PosMoveAway(i);
        }
    }

    private void PosRatherMoveAway(int i)
    {
        Vector3 direction = EQSList[i].position - warrior.transform.position;
        direction.Normalize();

        if (Vector3.Dot(direction, warrior.transform.forward) <= -0.5f)
        {
            if (Vector3.Distance(EQSList[i].position, warrior.transform.position) >= 1f &&
            Vector3.Distance(EQSList[i].position, warrior.transform.position) <= 3)
            {
                EQSList[i].score += 1;
            }
        }
    }
    private void DodgeSeries(int i)
    {
        // regarde si il fait une autre esquive
        if (typeWarrior != Types.NoviceWarrior && typeWarrior != Types.Boss &&
            warrior.tree.GetRootNode().childrenList[2].point > warrior.tree.GetRootNode().childrenList[0].point &&
             warrior.tree.GetRootNode().childrenList[2].point > warrior.tree.GetRootNode().childrenList[1].point)
        {
            PosRatherMoveAway(i);
        }
    }

    private void HideBehindObstacle()
    {
        // recupération de l'obstacle le plus proche
        float nearestPos = float.MaxValue;
        int indexNearestPos = 0;
        List<Obstacle> obstacleList = new List<Obstacle>();

        float distWarriorTarget = Vector3.Distance(warrior.transform.position, warrior.GetTarget().transform.position);

        for (int indexObstacle = 0; indexObstacle < objObstacleList.Count; indexObstacle++)
        {
            float distObstacleTarget = Vector3.Distance(objObstacleList[indexObstacle].transform.position, warrior.GetTarget().transform.position);

            // si l'obstacle est derrier nous on ne le vérifie pas 
            if (distObstacleTarget > distWarriorTarget)
            {
                continue;
            }

            float distWarriorObstacle = Vector3.Distance(warrior.transform.position, objObstacleList[indexObstacle].transform.position);

            if (nearestPos > distWarriorObstacle)
            {
                nearestPos = distWarriorObstacle;
                indexNearestPos = indexObstacle;
            }

            if(distWarriorObstacle <= 10.0f)
            {
                obstacleList.Add(objObstacleList[indexObstacle]);
            }
        }

        // donne les points a la position la plus adapter pour ne pas prendre de dégats sur une attaque a distance
        for (int i = 0; i < obstacleList.Count; i++)
        {
            // regarde de quelle coté est la cible par rapport au obstacle
            Vector3 directionTarget = warrior.GetTarget().transform.position - obstacleList[i].transform.position;

            directionTarget.Normalize();

            for (int j = 0; j < EQSList.Count; j++)
            {
                Vector3 direction =  EQSList[j].position - obstacleList[i].transform.position;
                direction.Normalize();

               
                // l'obstacle est devant la target
                if (Vector3.Dot(directionTarget, obstacleList[i].transform.forward) >= 0.70f)
                {
                    // prend la position derriere un obstacle
                    if (Vector3.Dot(direction, obstacleList[i].transform.forward) <= -0.40f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) >= 0f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) <= 2f)
                    {
                        EQSList[j].score += 2;

                        if (i == indexNearestPos)
                        {
                            EQSList[j].score += 1;
                        }
                    }
                }
                //prend la position gauche / droite
                else if (Vector3.Dot(directionTarget, obstacleList[i].transform.forward) > -0.70f &&
                    Vector3.Dot(directionTarget, obstacleList[i].transform.forward) < 0.70f)
                {
                    if (Vector3.Dot(direction, obstacleList[i].transform.forward) >= 0 &&
                        Vector3.Dot(direction, obstacleList[i].transform.forward) < 0.55f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) > 0.6f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) <= 1.5f)
                    {
                        //droite
                        if (warrior.GetTarget().transform.position.x < obstacleList[i].transform.position.x &&
                           EQSList[j].position.x > obstacleList[i].transform.position.x)
                        {
                            EQSList[j].score += 2;

                            if (i == indexNearestPos)
                            {
                                EQSList[j].score += 1;
                            }
                        }
                        //gauche
                        else if (warrior.GetTarget().transform.position.x > obstacleList[i].transform.position.x &&
                           EQSList[j].position.x < obstacleList[i].transform.position.x)
                        {
                            EQSList[j].score += 2;

                            if (i == indexNearestPos)
                            {
                                EQSList[j].score += 1;
                            }
                        }

                    }
                }
                // prend la position devant
                else if (Vector3.Dot(directionTarget, obstacleList[i].transform.forward) < -0.70f)
                {
                    if (Vector3.Dot(direction, obstacleList[i].transform.forward) >= 0.40f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) >= 0.1f &&
                        Vector3.Distance(obstacleList[i].transform.position, EQSList[j].position) <= 1.5f)
                    {
                        EQSList[j].score += 2;

                        if (i == indexNearestPos)
                        {
                            EQSList[j].score += 1;
                        }
                    }
                }

            }
        }
    }

    private void NoObstacleForHide()
    {
        for(int i = 0; i < EQSList.Count; i++)
        {
            Vector3 direction = EQSList[i].position - warrior.transform.position;
            direction.Normalize();

            if (Vector3.Dot(direction, warrior.transform.forward) >= 0.2f &&
                Vector3.Dot(direction, warrior.transform.forward) < 0.70f &&
                Vector3.Distance(warrior.transform.position, EQSList[i].position) > 1 &&
                Vector3.Distance(warrior.transform.position, EQSList[i].position) <= 5)
            {
                EQSList[i].score += 1;
            }
        }
    }
    private void EQSMovementDodgeDistance()
    {
        if (warrior.GetTarget() != null)
        {
            HideBehindObstacle();
            NoObstacleForHide();
            PosInSlope();
        }
    }

    public Vector3 SetPosSquare()
    {
        if(EQSList.Count > 0)
        {
            List<int> indexList = new List<int>();

            int random = 0;

            for (int i = 0; i < EQSList.Count; i++)
            {
                if (EQSList[i].score == SortValueList[0])
                {
                    indexList.Add(i);
                }
            }

            // choisi une position aleatoire parmi les positions adapté

            int index;

            if (indexList.Count > 1)
            {
                random = Random.Range(0, indexList.Count);
                index = indexList[random];
            }
            else
            {
                index = indexList[0];
            }

            return EQSList[index].position;
        }

        return warrior.transform.position;
       
    }

    private void TriScore() // tri les nombre par ordre decroissant
    {
        int valueScore;
        const int maxColor = 3;

        // remise des valeur au plus bas pour sort
        for (int i = 0; i < maxColor; i++)
        {
            SortValueList.Add(-1);
        }

        for (int j = 0; j < maxColor; j++)
        {
            valueScore = int.MinValue;

            for (int i = 0; i < EQSList.Count; i++)
            {
                if (EQSList[i].score == SortValueList[0] || EQSList[i].score == SortValueList[1])
                {
                    continue;
                }

                if (valueScore < EQSList[i].score)
                {
                    valueScore = EQSList[i].score;
                }
            }

            if (valueScore >= 0)
            {
                SortValueList[j] = valueScore;
            }
            else
            {
                SortValueList[j] = 0;
            }
        }

        // change la couleur des sphere

        for (int i = 0; i < EQSList.Count; i++)
        {
            if (EQSList[i].score == SortValueList[0])
            {
                Material mat = debugSphereList[i].GetComponent<MeshRenderer>().material;
                mat.color = Color.green;
            }
            else if (EQSList[i].score == SortValueList[1])
            {
                Material mat = debugSphereList[i].GetComponent<MeshRenderer>().material;
                mat.color = Color.yellow;
            }
            else
            {
                Material mat = debugSphereList[i].GetComponent<MeshRenderer>().material;
                mat.color = Color.red;
            }
        }
    }

    public void ClearEQSList()
    {
        if (EQSList.Count > 0)
        {
            for (int i = 0; i < debugSphereList.Count; i++)
            {
                EQSList[i].score = 0;
                Destroy(debugSphereList[i]);
            }

            EQSList.Clear();
            SortValueList.Clear();
            debugSphereList.Clear();
        }
    }

    public void ActiveSquareDodgeEQS()
    {
        InitPosSquare();

        switch(warrior.GetState())
        {
            case BaseScriptIA.State.Dodge:

                for (int i = 0; i < EQSList.Count; i++)
                {
                    AttackAfterDodge(i);
                    MoveAfterDodge(i);
                    DodgeSeries(i);
                }
                break;
            case BaseScriptIA.State.ToHide:
                EQSMovementDodgeDistance();
                break;
            case BaseScriptIA.State.AttackDistance:
                for (int i = 0; i < EQSList.Count; i++)
                {
                    MoveAfterDodge(i);
                }
                break;
            default:
                break;
        }
        TriScore();
    }

}
