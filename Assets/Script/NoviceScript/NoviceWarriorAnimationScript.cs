using System.Threading;
using UnityEngine;

public class NoviceWarriorAnimationScript : MonoBehaviour
{
    [SerializeField] private CapsuleCollider weaponCollider;
    private NoviceWarriorScript noviceWarrior;
    void Start()
    {
        noviceWarrior = GetComponent<NoviceWarriorScript>();
        weaponCollider.enabled = false;
    }

    public void ActiveCollider()
    {
        weaponCollider.enabled = true;
        noviceWarrior.audioSource.time = 0;
        noviceWarrior.audioSource.clip = noviceWarrior.attackSound;
        noviceWarrior.audioSource.Play();
    }

    public void EndDamage()
    {
        noviceWarrior.SetState(BaseScriptIA.State.Nothing);
    }

    public void DesactiveCollider()
    {
        weaponCollider.enabled = false;
    }

    public void EndAttack()
    {
        noviceWarrior.SetBoolAttack(false);
        noviceWarrior.SetState(BaseScriptIA.State.Nothing);
        noviceWarrior.objTouchByWeapon.Clear();
        noviceWarrior.audioSource.time = 0;
    }
}
