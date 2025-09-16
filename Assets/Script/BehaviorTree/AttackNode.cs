using UnityEngine;

public class AttackNode : MonoBehaviour
{
    // pour les test
    public Warrior warrior;

    public Node node;

    public Node Leaf1;
    public Node Leaf2;
    public void Awake()
    {
        node = new Node();

        Leaf1 = new Node();
        Leaf2 = new Node();

        node.AddChild(Leaf1);
        node.AddChild(Leaf2);
    }

    public Node.States EvaluateState()
    {
        Warrior target = warrior.GetTarget().GetComponent<Warrior>();

        if (target.GetBoolAttack())
        {
            // states de la feuille "esquive"
            return node.childrenList[0].states = Node.States.Success;
        }

        // states de la feuille "attaque"
        return node.childrenList[1].states = Node.States.Success;
    }

    public void Update()
    {
        if (node.childrenList[0].states == Node.States.Running)
        {
            //Debug.Log("ESQUIVE");
            warrior.SetState(Warrior.State.Dodge);
            warrior.tree.GetRootNode().ResetChildrenState();
        }
        else if (node.childrenList[1].states == Node.States.Running)
        {
            // reste dans la fonction attaque qui reset automatiquement
            Debug.Log("ATTAQUE");
        }
    }
}
