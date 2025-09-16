using System.Collections.Generic;
using UnityEngine;

public class SpawnWeapon : MonoBehaviour
{
    [SerializeField] List<GameObject> weapons;
    void Awake()
    {
        Player player = GetComponentInParent<Player>();

        Instantiate(weapons[player.GetWeaponID()],this.transform.position,Quaternion.Euler(-184, 0, 0), this.transform);
    }

}
