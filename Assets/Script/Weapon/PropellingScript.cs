using UnityEngine;

public class PropellingScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        BaseScriptIA warrior = other.gameObject.GetComponent<BaseScriptIA>();
        Player player = GetComponentInParent<Player>();

        if (warrior != null)
        {
            if(warrior.GetIdTeam() != player.GetIdTeam())
            {
                warrior.SetState(BaseScriptIA.State.Explode);
                Vector3 pos = warrior.transform.position;
                warrior.SetPosAfterBlast(pos);
            }
          
        }
    }
}
