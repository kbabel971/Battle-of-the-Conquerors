using UnityEngine;

public class DodgeNode : Node
{
    States state = States.Running;
    public void Start()
    {
        Debug.Log("DodgeNode");
    }

    public void Update()
    {
        switch (state)
        {
            case States.Success:
                Debug.Log("Dodge : Success");
                break;
            case States.Running:
                Debug.Log("Dodge : Running");
                break;
            case States.Failed:
                Debug.Log("Dodge : Failed");
                break;
            default:
                break;
        }

    }
}
