using UnityEngine;

public class EnergyBallScript : MonoBehaviour
{
    private float speedForward = 15f;
    private float speedUp = 1f;
    [SerializeField] private int dammage = 10;
    public bool activedByNoviceWarrior = false;
    public  GameObject parent;

    public Material material;
    public float dissolveSpeed = 0.001f;
    private float dissolveValue = 0f;
    void Start()
    {
        material = GetComponent<MeshRenderer>().materials[0];
    }

    private void Move()
    {
        transform.position += transform.forward * speedForward * Time.deltaTime;
        transform.position -= transform.up * speedUp * Time.deltaTime;
    }

    // Update is called once per frame
    void Update()
    {

        dissolveValue += Time.deltaTime * dissolveSpeed;
       
        material.SetFloat("_DissolveAmount", dissolveValue);

        if (dissolveValue >= 1.0f)
        {
            dissolveValue = 0;
        }

        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<EnergyBallScript>() != null)
        {
            gameObject.SetActive(false);
            return;
        }

        if (other != null && parent != null && other.GetComponentInParent<Transform>().gameObject != null && other.GetComponentInParent<Transform>().gameObject == parent)
        {
            return;
        }

        if(other.transform.name == "weaponjoint5")
        {
            return;
        }



        BaseScriptIA warrior = other.gameObject.GetComponent<BaseScriptIA>();
        Player player = other.gameObject.GetComponent<Player>();

        NoviceWarriorScript noviceWarrior = FindAnyObjectByType<NoviceWarriorScript>();
        NoviceWarriorScript noviceWarriorOther = other.gameObject.GetComponent<NoviceWarriorScript>();

        if (warrior != null)
        {
            warrior.SetState(BaseScriptIA.State.Explode);
            warrior.TakeDamage(dammage);
            Vector3 pos = warrior.transform.position;
            warrior.SetPosAfterBlast(pos);
        }
        else if (player != null)
        {
            player.TakeDamage(dammage);
            player.SetBoolIsExplosed(true);
            Vector3 pos = player.transform.position + (player.transform.forward * 3);
            player.SetPosAfterBlast(pos);

            if(activedByNoviceWarrior)
            {
                noviceWarrior.Score("+");
                //noviceWarrior.Cost();
            }
        }
        else if(noviceWarriorOther != null)
        {
            noviceWarriorOther.Score("-");
        }

        gameObject.SetActive(false);
    }
}
