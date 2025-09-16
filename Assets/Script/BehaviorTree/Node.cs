using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public enum States
    {
        Success,
        Running,
        Failed,
    }

    //protected int currentChild;

    //public int currentNode = 0;

    public States states;   
    public List<Node> childrenList = new List<Node>();
    public int point = 0;
   // public string name;

    public void AddChild(Node child)
    {
        childrenList.Add(child);
    }

    public virtual void ResetChildrenState()
    {
        states = States.Failed;

        foreach (Node child in childrenList)
        {
            child.ResetChildrenState();
        }
    }

    //Deep Copy of the node
    public List<Node> Clone()
    {
        List<Node> list = new List<Node>(); //create new list empty

        for (int i = 0; i < childrenList.Count; i++)
        {
            Node newNode = new Node(); //addd a new node
            Node beforeNode = childrenList[i]; //get the reference of node

            newNode.states = beforeNode.states;
            newNode.point = beforeNode.point;

            newNode.childrenList = beforeNode.Clone();

            list.Add(newNode);
        }

        return list;
    }

}
