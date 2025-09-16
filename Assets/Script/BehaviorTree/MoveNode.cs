using UnityEngine;

public class MoveNode : MonoBehaviour 
{
    public Node node;
    public Warrior warrior;

    private void Awake()
    {
        node = new Node();
    }
    public void PrintNode()
    {
        Debug.Log("MoveNode");
    }

    public Node.States EvaluateState()
    {
       if(Vector3.Distance(warrior.GetTarget().transform.position,warrior.transform.position) <= 2f)
        {
            return node.states = Node.States.Success;
        }

        return node.states = Node.States.Failed;
    }

    private void Update()
    {
        if(node.states == Node.States.Running)
        {
            warrior.SetState(Warrior.State.Move);
            warrior.tree.GetRootNode().ResetChildrenState();
        }
    }
}
