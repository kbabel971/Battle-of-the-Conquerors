using UnityEngine;

public class BossAnimationScript : MonoBehaviour
{
    [SerializeField] private CapsuleCollider weaponCollider;
    private BaseScriptIA boss;
    void Start()
    {
        boss = GetComponent<BaseScriptIA>();
        weaponCollider.enabled = false;
    }

    public void ActiveCollider()
    {
        weaponCollider.enabled = true;
        boss.audioSource.time = 0;
        boss.audioSource.clip = boss.attackSound;
        boss.audioSource.Play();
    }

    public void EndDamage()
    {
        boss.SetState(BaseScriptIA.State.Nothing);
    }

    public void DesactiveCollider()
    {
        weaponCollider.enabled = false;
    }

    public void EndAttack()
    {
        boss.SetBoolAttack(false);
        boss.SetState(BaseScriptIA.State.Nothing);
        boss.objTouchByWeapon.Clear();
        boss.audioSource.time = 0;
    }
}
