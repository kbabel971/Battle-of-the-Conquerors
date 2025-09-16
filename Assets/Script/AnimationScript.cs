using UnityEngine;
using UnityEngine.Audio;

public class AnimationScript : MonoBehaviour
{
    private Types typeWarrior;

    private BaseScriptIA warrior;
    [SerializeField] private CapsuleCollider[] weaponCollider;

    private void Start()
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

        foreach (var item in weaponCollider)
        {
            item.enabled = false;
        }
       
    }
    public void EndAnimAttack()
    {
        // permet de suivre la cible apres l'attaque
        warrior.SetBoolStopLook(false);

        warrior.SetBoolAttack(false);
        warrior.SetBoolEndAttack(true);

        warrior.learningMachine.endAttack = true;

        if(warrior.GetTarget() != null)
        {
            if (!warrior.GetBoolBrowseLeaf() && warrior.GetTarget().CompareTag("Warrior") ||
                !warrior.GetBoolBrowseLeaf() && warrior.GetTarget().CompareTag("Player"))
            {
                warrior.learningMachine.GetInformation();
            }
        }

        if(warrior.GetState() != BaseScriptIA.State.Explode)
        {
            warrior.SetState(Warrior.State.None);
        }

        warrior.objTouchByWeapon.Clear();
        warrior.audioSource.time = 0;
    }

    public void StartSoundAttack()
    {
        warrior.audioSource.time = 0;
        warrior.audioSource.clip = warrior.attackSound;
        warrior.audioSource.Play();
    }

    public void Active_Desactive_Collider()
    {
        foreach (var item in weaponCollider)
        {
            if (!item.enabled)
            {
                item.enabled = true;

                // arret de suivre la cible pendant l'attaque
                warrior.SetBoolStopLook(true);
            }
            else
            {
                item.enabled = false;
                warrior.audioSource.time = 0;
            }
        }
     
    }
}
