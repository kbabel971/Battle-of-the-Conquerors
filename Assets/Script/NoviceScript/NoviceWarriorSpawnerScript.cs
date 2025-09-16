using UnityEngine;

public class NoviceWarriorSpawnerScript : MonoBehaviour
{
    [SerializeField] private GameObject noviceWarrior;
    void Start()
    {
        Instantiate(noviceWarrior, this.transform.position, this.transform.rotation);
    }
}
