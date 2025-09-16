using System.Threading;
using UnityEngine;

public class PlayerAnimationScript : MonoBehaviour
{
    private Player player;
    [SerializeField] private CapsuleCollider[] weaponCollider;
    void Start()
    {
        player = GetComponent<Player>();
    }

    public void EndAttack()
    {

        player.SetBoolEndAttack(true);
        player.anim.ResetTrigger("Attack");
        player.nbComboAttack--;
        player.alreadyComboAttack++;

        if (player.fullCombo && player.nbComboAttack == 0)
        {
            player.fullCombo = false;
            player.alreadyComboAttack = 0;
        }

        if (player.nbComboAttack == 0)
        {
            player.SetBoolAttack(false);
        }

        player.explodeOpponent = false;
        player.objTouchByWeapon.Clear();
    }

    public void StopFullCombo()
    {
        player.fullCombo = false;
        player.alreadyComboAttack = 0;
    }

    public void ActiveBoolExplode()
    {
        player.explodeOpponent = true;
    }

    public void ActiveCol()
    {
        player.audioSource.time = 0;
        player.audioSource.clip = player.attackSound;
        player.audioSource.Play();

        player.objTouchByWeapon.Clear();

        foreach (var item in weaponCollider)
        {
            item.enabled = true;
        }
        player.attack = true;
    }

    public void DesactiveCol()
    {
        player.audioSource.time = 0;

        foreach (var item in weaponCollider)
        {
            item.enabled = false;
        }
    }

    public void Active_Desactive_Collider()
    {

        foreach (var item in weaponCollider)
        {

            if (!item.enabled)
            {
                player.objTouchByWeapon.Clear();
                item.enabled = true;

                // arret de suivre la cible pendant l'attaque
                player.attack = true;
            }
            else
            {
                item.enabled = false;
            }
        }
    }

}
