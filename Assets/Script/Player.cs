using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    private enum MouvementType
    {
        forward,
        back,
        left,
        right,
        count
    }

    private KeyCode[] mouvementKey = new KeyCode[(int)MouvementType.count]
        {
            KeyCode.W,KeyCode.S,KeyCode.A,KeyCode.D
        };

    [SerializeField] private float speed;
    [SerializeField] private int life;
    private int maxLife;
    [SerializeField] private GameObject energyBallPrefab;

    // variable pour les armes
    public Transform PosHand;

    public int WeaponID;
    public CapsuleCollider WeaponCollider = new CapsuleCollider();

    public Animator anim;

    float timerEndAttackDistance = 0;

    private Vector3 animVelocity;

    public bool attack = false;
    private bool attackDistance = false;
    public List<GameObject> objTouchByWeapon = new List<GameObject>();

    private int idTeam = 1;

    private bool endAttack = false;

    public int gold;

    // variable for explode state 
    private bool isExplode = false;
    private Vector3 posAfterBlast;
    private bool stopForce = false;
    private int powerForce = 2;

    // Menu
    protected MenuGame menu;

    // Combo
    public int nbComboAttack = 0;
    public int alreadyComboAttack = 0;
    public int totalComboAttack = 4;
    public bool fullCombo = false;
    public bool explodeOpponent = false;

    // UI
    public Image fillImage;

    public Canvas canvasEndScreen;
    public TextMeshProUGUI DefeatText;
    public RawImage PlayerEnergyBallImage;

    BossManager bossManager;

    public AudioSource audioSource;
    public AudioClip damageSound;
    public AudioClip attackSound;

    public bool trainingScene;

    private float timerActiveGravity = 3.0f;
    Rigidbody rb;

    public void GiveGold(int _gold)
    {
        gold += _gold;
    }

    public int GetWeaponID()
    {
        return WeaponID;
    }
    public void SetBoolIsExplosed(bool _value)
    {
        isExplode = _value;
    }

    public void SetPosAfterBlast(Vector3 pos)
    {
        posAfterBlast = pos;
    }
    string path;
    void Start()
    {
        anim = GetComponent<Animator>();

        anim.SetInteger("WeaponID", WeaponID);

        audioSource = GetComponent<AudioSource>();

        rb = GetComponent<Rigidbody>();

        animVelocity = Vector3.zero;

        GameObject Weapon = GetComponentInChildren<Weapon>().gameObject;
        WeaponCollider = Weapon.GetComponent<CapsuleCollider>();

        menu = FindAnyObjectByType<MenuGame>();
        maxLife = life;

         path = Application.persistentDataPath + "/PlayerID.txt";
        string[] lines = File.ReadAllLines(path);

        gold = int.Parse(lines[0]);
        //  WeaponID = int.Parse(lines[1]);

        Cursor.visible = false; // Cache le curseur
        Cursor.lockState = CursorLockMode.Locked; // Verrouille le curseur au centre de l'écran

        bossManager = FindAnyObjectByType<BossManager>();

        List<Image> images = FindObjectsByType<Image>(FindObjectsSortMode.None).ToList();

        foreach (Image image in images)
        {
            if (image.CompareTag("PlayerHealthBar"))
            {
                fillImage = image;
                return;
            }
        }

      
    }
    private void LateUpdate()
    {
        if (GetComponentInChildren<Weapon>() != null && GetComponentInChildren<Weapon>().gameObject != null)
        {
            GameObject Weapon;
            Weapon = GetComponentInChildren<Weapon>().gameObject;

            WeaponCollider = Weapon.GetComponent<CapsuleCollider>();
        }

    }

    public int GetIdTeam()
    {
        return idTeam;
    }
    private void MouseMouvement()
    {
        float x = Input.GetAxis("Mouse X");

        transform.rotation *= Quaternion.Euler(0, x, 0);
    }

    public void EndAnimDead()
    {
        using (StreamWriter writer = new StreamWriter(path, false))
        {
            writer.WriteLine(gold);
            writer.WriteLine(WeaponID);
            writer.Close();
        }

        SceneManager.LoadScene(0);
    }

    private void Explode()
    {
        if (isExplode)
        {
            
            CapsuleCollider collider = GetComponent<CapsuleCollider>();

            if (Vector3.Distance(transform.position, posAfterBlast) >= 6)
            {
                stopForce = true;
            }

            if (!stopForce)
            {
                rb.useGravity = false;
                rb.AddRelativeForce(transform.up * powerForce * Time.deltaTime, ForceMode.Impulse);
                rb.AddRelativeForce(transform.forward * powerForce * Time.deltaTime, ForceMode.Impulse);
            }

            if (stopForce)
            {
                rb.useGravity = true;
            }
        }
    }

    private void Move()
    {
        if (!isExplode)
        {
            // deplacement avant / arriere
            if (Input.GetKey(mouvementKey[(int)MouvementType.forward]))
            {
                animVelocity += transform.forward * speed * Time.deltaTime;
                transform.position += transform.forward * speed * Time.deltaTime;
            }
            else if (Input.GetKey(mouvementKey[(int)MouvementType.back]))
            {
                animVelocity -= transform.forward * speed * Time.deltaTime;
                transform.position -= transform.forward * speed * Time.deltaTime;
            }
            else
            {
                // velocite pour l'animator
                if (!Input.GetKey(mouvementKey[(int)MouvementType.left]) &&
                    !Input.GetKey(mouvementKey[(int)MouvementType.right]))
                {
                    animVelocity = Vector3.zero;
                }

            }

            // deplacement gauche / droite
            if (Input.GetKey(mouvementKey[(int)MouvementType.left]))
            {
                animVelocity -= transform.right * speed * Time.deltaTime;
                transform.position -= transform.right * speed * Time.deltaTime;
            }
            else if (Input.GetKey(mouvementKey[(int)MouvementType.right]))
            {
                animVelocity += transform.right * speed * Time.deltaTime;
                transform.position += transform.right * speed * Time.deltaTime;
            }
            else
            {
                // velocite pour l'animator
                if (!Input.GetKey(mouvementKey[(int)MouvementType.forward]) &&
                    !Input.GetKey(mouvementKey[(int)MouvementType.back]))
                {
                    animVelocity = Vector3.zero;
                }
            }
        }

        Explode();

    }

    private void ResetVariableExplode()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        CapsuleCollider collider = GetComponent<CapsuleCollider>();

        stopForce = false;
        rb.linearVelocity = Vector3.zero;
        isExplode = false;
    }

    bool stopFullCombo = false;

    private void Attack()
    {
        if (nbComboAttack == 0)
        {
            attack = false;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            if (nbComboAttack == 0)
            {
                attack = true;
                anim.SetTrigger("Attack");
                stopFullCombo = true;
            }

            if (!fullCombo && nbComboAttack < totalComboAttack - alreadyComboAttack && stopFullCombo)
            {
                nbComboAttack++;
            }

            if (nbComboAttack == totalComboAttack - alreadyComboAttack)
            {
                fullCombo = true;
                stopFullCombo = false;
            }

            endAttack = false;
        }

        anim.SetInteger("ComboAttack", nbComboAttack);

        if (Input.GetButtonDown("Fire2") && !attackDistance)
        {
            if(PlayerEnergyBallImage)
            {
                PlayerEnergyBallImage.gameObject.SetActive(false);
            }
           
            attackDistance = true;
            Vector3 spawnPosition = transform.position;
            spawnPosition.y += 1;
            spawnPosition += transform.forward;
            Quaternion rotation = Camera.main.GetComponent<Transform>().rotation;

            GameObject obj = Instantiate(energyBallPrefab, spawnPosition, rotation);
            EnergyBallScript ball = obj.GetComponent<EnergyBallScript>();
            ball.parent = transform.gameObject;
        }

        if (attackDistance)
        {
            timerEndAttackDistance += Time.deltaTime;

            if (timerEndAttackDistance > 5.0f)
            {
                if (PlayerEnergyBallImage)
                {
                    PlayerEnergyBallImage.gameObject.SetActive(true);
                }
                
                attackDistance = false;
                timerEndAttackDistance = 0;
            }
        }

    }

    public void TakeDamage(int _damage)
    {
        if(!trainingScene)
        {
            life -= _damage;
        }
      

        audioSource.time = 0;
        audioSource.clip = damageSound;
        audioSource.Play();

        anim.ResetTrigger("Damage");
        anim.SetTrigger("Damage");

        if(fillImage != null && !trainingScene)
        {
            fillImage.fillAmount = (float)life / maxLife;
        }
      
    }

    private void Dead()
    {
        anim.SetTrigger("Dead");
    }

    public int GetLife()
    {
        return life;
    }

    public bool GetBoolAttack()
    {
        return attack;
    }

    public bool GetBoolAttackDistance()
    {
        return attackDistance;
    }

    public bool GetBoolEndAttack()
    {
        return endAttack;
    }

    public void SetBoolEndAttack(bool _endAttack)
    {
        endAttack = _endAttack;
    }

    public void SetBoolAttack(bool value)
    {
        attack = value;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {
            gold += 5000;
        }

        if (!rb.useGravity)
        {
            timerActiveGravity -= Time.deltaTime;

            if(timerActiveGravity < 0 )
            {
                rb.useGravity = true;
                timerActiveGravity = 3.0f;
            }
        }

        if (menu != null && menu.pause)
        {
            Cursor.visible = true; 
            Cursor.lockState = CursorLockMode.None;
            anim.speed = 0f;
            return;
        }
        else
        {
            anim.speed = 1f;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        
       

        if(bossManager && !bossManager.endGame || bossManager == null)
        {
            if (life <= 0 && bossManager)
            {
                bossManager.endGame = true;
                if(!canvasEndScreen.gameObject.activeSelf)
                {
                    canvasEndScreen.gameObject.SetActive(true);
                    DefeatText.gameObject.SetActive(true);
                }
                Dead();
                return;
            }

            if (attack)
            {
                animVelocity = new Vector3(0, 0, 0);
                anim.SetFloat("Velocity", animVelocity.magnitude);
            }

           // if (!attack)
           // {
                anim.SetFloat("Velocity", animVelocity.magnitude);

                Move();
                MouseMouvement();
            //}
            Attack();
        }
        else
        {
            if(bossManager.endGame && life > 0)
            {
                nbComboAttack = 0;
                anim.speed = 0.1f;
            }
            else if(bossManager.endGame && life <= 0)
            {
                nbComboAttack = 0;
                anim.speed = 1f;
            }
        }
      
    }

    private void OnCollisionEnter(Collision collision)
    {
        // reset apres avoir retoucher le sol
        if (isExplode && collision.gameObject.CompareTag("Terrain") || isExplode && collision.gameObject.CompareTag("Spawner"))
        {
            ResetVariableExplode();
            timerActiveGravity = 3.0f;
        }
    }
}
