using UnityEngine;

public class TesrArbrededecision : MonoBehaviour
{
    private BaseScriptIA warrior;
    private Types typeWarrior;

    //   public MoveNode moveNode;
    //  public AttackNode attackNode;

    Node root = new Node();

    Node attack = new Node();
    Node move = new Node();
    Node dodge = new Node();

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

        // arbre en mieux 
        root.AddChild(attack);
        root.AddChild(move);
        root.AddChild(dodge);
    }

    // pour donner ou enlever des point a une feuille choisit ( 0 = feuille "attack) , ( 1 = feuille "move") , ( 2 = feuille "dodge")
    public void GiveLeafPoint(int _leaf, int _point)
    {
        root.childrenList[_leaf].point += _point;
    }

    public Node GetRootNode()
    {
        return root;
    }

    private void DebugState()
    {
        int verifLeafPoint = 0;

        for (int i = 0; i < root.childrenList.Count; i++)
        {
            verifLeafPoint += root.childrenList[i].point;
        }
        //debug pour voir les enchainement des etat
        for (int i = 0; i < verifLeafPoint; i++)
        {
            int index = 0;
            int valuePoint = int.MinValue;

            // regarder qui est la plus grande valeur
            for (int j = 0; j < root.childrenList.Count; j++)
            {
                if (valuePoint < root.childrenList[j].point)
                {
                    valuePoint = root.childrenList[j].point;
                    index = j;
                }
            }

            root.childrenList[index].point -= 1;

            if (index == 0)
            {
                Debug.Log("attack");
            }
            else if (index == 1)
            {
                Debug.Log("move");
            }
            else
            {
                Debug.Log("dodge");
            }
        }
        warrior.SetState(Warrior.State.Debug);
    }

    public void Tree()
    {
        warrior.SetBoolBrowseLeaf(true);

        // verifie si toute les feuilles ont été utilisé
        int verifLeafPoint = 0;

        for (int i = 0; i < root.childrenList.Count; i++)
        {
            verifLeafPoint += root.childrenList[i].point;
        }

        // permet a l'ia de redecider de ses actions a faire
        if (verifLeafPoint == 0) // == 0
        {
            warrior.SetBoolBrowseLeaf(false);
            warrior.learningMachine.GetInformation();
            warrior.SetState(Warrior.State.Move);
            return;
        }

        int index = 0;
        int valuePoint = int.MinValue;

        //// TEST DE DIFFERENTE SEQUENCE POUR TRAVAILLER SUR LE SCORE DE L'IA
        //root.childrenList[0].point = 0; // ATTACK
        //root.childrenList[1].point = 3; // MOVE
        //root.childrenList[2].point = 5; // ESQUIVE

        // regarder qui est la plus grande valeur
        for (int i = 0; i < root.childrenList.Count; i++)
        {
            if (valuePoint < root.childrenList[i].point)
            {
                valuePoint = root.childrenList[i].point;
                index = i;
            }
        }

        root.childrenList[index].states = Node.States.Running;

        if (root.childrenList[0].states == Node.States.Running)
        {
            //Debug.Log("attack");
            warrior.SetState(Warrior.State.Attack);
        }
        else if (root.childrenList[1].states == Node.States.Running)
        {
           // Debug.Log("move");
            warrior.SetState(Warrior.State.Move);
        }
        else if (root.childrenList[2].states == Node.States.Running)
        {
           // Debug.Log("dodge");
            warrior.SetState(Warrior.State.Dodge);
        }

        // systeme pour passer directement a un autre etat
        //   root.childrenList[index].point = 0;

        // systeme pour effectuer peut etre le meme etat si il a toujours plus de point 
        if (root.childrenList[index].point != 0)
        {
            root.childrenList[index].point -= 1;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Tree();
        }
    }
}
