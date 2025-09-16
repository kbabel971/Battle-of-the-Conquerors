using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;


public class BaseScriptIA : MonoBehaviour
{
    public enum State
    {
        Attack,
        AttackDistance,
        Dodge,
        Move,
        Count_Novice,
        Nothing,
        None,
        Dead,
        ToHide,
        Choice,
        Explode,
        Debug,
        TakeDamage
    }

    public Vector3 LastTargetPos;

    protected Player player;
    [SerializeField] protected GameObject energyBallPrefab;

    [SerializeField] protected int idTeam;
    [SerializeField] protected int life = 100;

    public TesrArbrededecision tree;
    public LearningMachine learningMachine;
    protected bool firstChoice = true;
    protected bool browseLeaf = false;

    // update des list d'entité
    public bool UpdateListWhenWarriorDead = true;

    // variable pour les cibles de l'ennemi
    protected List<Spawner> targetSpawnerList = new List<Spawner>();
    protected GameObject target;
    protected int lenghtTargetList;

    // detection des autres entité
    protected float detectionAngle = 180.0f;
    protected float detectionRange = 5f;
    protected List<BaseScriptIA> otherWarriorList = new List<BaseScriptIA>();
    protected int lenghtListWarrior;
    protected bool hadGetList = false;

    // se proteger d'une attaque a distance
    protected bool toHide = false;
    protected float timerHide = 2;
    Vector3 hideOut;

    // recupere les obstacle sur la map
    protected List<Obstacle> objObstacleList = new List<Obstacle>();

    protected NavMeshAgent agent;
    protected Animator anim;

    protected State state;

    // variable for attack
    [SerializeField] protected float rateAttack = 1f;
    protected float timerAttack;
    protected bool attack = false;
    protected bool endAttack = false;
    protected bool attackDistance = false;
    [SerializeField] protected float distanceAttack = 2f;
    public List<GameObject> objTouchByWeapon = new List<GameObject>();

    // variable for dead
    protected bool isDead = false;

    protected bool isDodge = false;
    protected Vector3 dodgePosition = new Vector3();

    protected EQS eqs;

    protected bool stopLook = false;
    protected float offsetToHideDistance = 20.0f;

    // UI healthBar
    [SerializeField] protected Canvas canvasHealtBar;
    [SerializeField] protected Image HealtBar;
    private float valueHealth = 0;
    protected int maxLife;

    // explode state 
    private Vector3 posAfterBlast;
    protected bool stopForce = false;
    private int powerForce = 10;
    protected float timerState = 6.0f;

    // Menu
    protected MenuGame menu;

    //UI
    protected HealthBarUI healthBar;

    // Mesh
    public GameObject meshRenderer;
    public bool isCurrentlyVisible;

    protected BossManager bossManager;

    public bool isActive = false;

    public AudioSource audioSource;

    public AudioClip attackSound;
    public AudioClip damageSound;

    public virtual void ActiveWarrior()
    {

    }

    public virtual void DesactiveWarrior()
    {

    }

    public void SetHealthBar(HealthBarUI bar)
    {
        healthBar = bar;
        healthBar.SetHealth(life, maxLife);
    }

    public void SetPosAfterBlast(Vector3 pos)
    {
        posAfterBlast = pos;
    }

    // recupere la cible visé
    public GameObject GetTarget()
    {
        return target;
    }

    public NavMeshAgent GetAgent()
    { 
        return agent;
    }

    public State GetState()
    {
        return state;
    }
    public void SetState(State _state)
    {
        state = _state;
    }

    // tri les spawner pour garder que ceux des adversaires
    public void cleanListSpawner()
    {
        lenghtTargetList = targetSpawnerList.Count;

        if (targetSpawnerList.Count > 0)
        {
            for (int i = lenghtTargetList - 1; i >= 0; i--)
            {
                if (targetSpawnerList[i].GetIdTeam() == idTeam)
                {
                    targetSpawnerList.RemoveAt(i);
                }
            }
        }
    }
    public void cleanListOtherWarrior()
    {
        //  otherWarriorList = FindObjectsByType<BaseScriptIA>(FindObjectsSortMode.None).ToList();
        WarriorManager warriorManager = FindAnyObjectByType<WarriorManager>();

        if (otherWarriorList.Count > 0)
        {
            otherWarriorList.Clear();
        }

        lenghtListWarrior = warriorManager.allWarriorList.Count;

        for (int i = 0; i < lenghtListWarrior; i++)
        {
            otherWarriorList.Add(warriorManager.allWarriorList[i]);
        }

        if (otherWarriorList.Count > 0)
        {
            for (int i = lenghtListWarrior - 1; i >= 0; i--)
            {
                if (otherWarriorList[i].GetIdTeam() == idTeam || otherWarriorList[i].GetIsDead())
                {
                    otherWarriorList.RemoveAt(i);
                }
            }
        }
    }

    // recupere dans quelle equipe fait partie le guerrier
    public int GetIdTeam()
    {
        return idTeam;
    }

    // recupere si il est mort ou non
    public bool GetIsDead()
    {
        return isDead;
    }

    public void SetIsDead(bool _IsDead)
    {
        isDead = _IsDead;
    }

    public int GetLife()
    {
        return life;
    }

    public bool GetBoolAttack()
    {
        return attack;
    }

    public void SetBoolAttack(bool _attack)
    {
        attack = _attack;
    }

    public bool GetBoolEndAttack()
    {
        return endAttack;
    }

    public void SetBoolEndAttack(bool _endAttack)
    {
        endAttack = _endAttack;
    }

    public bool GetBoolAttackDistance()
    {
        return attackDistance;
    }

    public float GetDistanceAttack()
    {
        return distanceAttack;
    }

    public void SetBoolAttackDistance(bool _AttackDistance)
    {
        attackDistance = _AttackDistance;
    }

    public bool GetBoolBrowseLeaf()
    {
        return browseLeaf;
    }

    public void SetBoolBrowseLeaf(bool _bool)
    {
        browseLeaf = _bool;
    }

    public bool GetBoolStopLook()
    {
        return stopLook;
    }

    public void SetBoolStopLook(bool _value)
    {
        stopLook = _value;
    }

    // donne les degats reçu

    private void UpdateHealthBar(float value)
    {
        Vector3 scale = HealtBar.rectTransform.localScale;

        float health = life / (float)maxLife * 5;

        valueHealth = (HealtBar.rectTransform.localScale.x - health) / 2;

        // modification scale

        scale.x = health;

        if (scale.x <= 0)
        {
            scale.x = 0;
        }

        HealtBar.rectTransform.localScale = scale;

        // modification position
        Vector3 position = HealtBar.rectTransform.localPosition;

        if (life == maxLife)
        {
            position.x = 0;
        }
        else
        {
            position.x += valueHealth;
        }
        HealtBar.rectTransform.localPosition = position;

    }

    virtual public void TakeDamage(int _damage)
    {
        audioSource.time = 0;
        life -= _damage;
        // UpdateHealthBar(_damage);
        audioSource.clip = damageSound;
        audioSource.Play();

        if(state != State.TakeDamage && state != State.Explode)
        {
            lastState = state;
        }
        else
        {
            lastState = State.Move;
        }
        
        if(state != State.Explode)
        {
            state = State.TakeDamage;

            anim.ResetTrigger("Dammage");
            anim.SetTrigger("Dammage");
        }
       
        if(agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
        }

        life = Mathf.Clamp(life, 0, maxLife);

        // Met à jour la barre de vie
        if (healthBar != null)
        {
            healthBar.SetHealth(life, maxLife);
        }
    }

    protected State lastState;

    public void EndAnimDamage()
    {
        if(state != State.Explode)
        {
            state = lastState;
        }
        
        if(agent.enabled)
        {
            agent.isStopped = false;
        }
        
    }

    // donnera la prochaine cible viser
    public void ChangeTarget()
    {
        target = null;

        cleanListSpawner();
       // cleanListOtherWarrior();

        if (targetSpawnerList.Count > 0)
        {
            target = targetSpawnerList[0].gameObject;
        }
        else if (otherWarriorList.Count > 0)
        {
            for (int i = 0; i < otherWarriorList.Count;i++)
            {
                if (otherWarriorList[i].gameObject.activeSelf)
                {
                    target = otherWarriorList[i].gameObject;
                }
                
            }
        }
        else
        {
            target = player.gameObject;

           
        }

        if (target == null)
        {
            if (agent != null && agent.enabled)
            {
                agent.ResetPath();
            }
        }

        state = State.Move;
      
        if (agent != null && agent.enabled)
        {
            agent.isStopped = false;
            if(target != null)
            {
                agent.SetDestination(target.transform.position);
            }
           
        }
    }

    // pour mettre a jour la liste des autre guerrier qu'on peut affronter
    public void SetCanUpdateList(bool _HadGetList)
    {
        hadGetList = _HadGetList;
    }

    // fonction base des états de l'ia
    virtual protected void DoNothing()
    {
        // arret du déplacement
        if (agent.enabled)
        {
            agent.isStopped = true;
        }

        if (target != null)
        {
            if (target.CompareTag("Spawner"))
            {
                if (Vector3.Distance(transform.position, target.transform.position) > distanceAttack)
                {
                    state = State.Move;
                    return;
                }
                state = State.Attack;
            }
            else
            {
                state = State.Choice;
            }
        }
    }

    virtual public void OpponentsIsRange()
    {
        //  changement de target pour affronter un player
        if (player != null && Vector3.Distance(transform.position, player.transform.position) < detectionRange &&
            idTeam != player.GetComponent<Player>().GetIdTeam() /*&& target.CompareTag("Spawner")*/)
        {
            target = player.gameObject;
        }

        // changement de target pour affronter un ennemi
        foreach (var warrior in otherWarriorList)
        {
            if (Vector3.Distance(transform.position, warrior.transform.position) < detectionRange /*&& target.CompareTag("Spawner")*/) // a portée
            {
                target = warrior.gameObject;
            }

        }
    }

    virtual public void StopMove()
    {
        if (target != null && agent.enabled)
        {
            // déplacement
            if (Vector3.Distance(target.transform.position, transform.position) >= distanceAttack)
            {
                
            }
            // arret du déplacement
            else
            {
                if (agent.enabled)
                {
                    agent.isStopped = true;
                    state = State.None;
                }

            }
        }
    }

    virtual public void Move()
    {
        // permet a l'agent de pouvoir se déplacer

        if (agent.enabled && target != null && Vector3.Distance(target.transform.position, transform.position) >= distanceAttack)
        {
            agent.isStopped = false;
        }

        if(!agent.enabled)
        {
           state = State.Explode;
            
        }

        if (target != null /*&& !toHide*/ && agent.enabled)
        {
            // déplacement
            if (Vector3.Distance(target.transform.position, transform.position) >= distanceAttack)
            {
               // agent.SetDestination(target.transform.position);
            }
            // arret du déplacement
            else
            {
                if (agent.enabled)
                {
                    agent.isStopped = true;
                    state = State.None;
                }
               
            }
        }

        ////  changement de target pour affronter un player
        //if (player != null && Vector3.Distance(transform.position, player.transform.position) < detectionRange &&
        //    idTeam != player.GetComponent<Player>().GetIdTeam() && target.CompareTag("Spawner"))
        //{
        //    target = player.gameObject;
        //}

        //// changement de target pour affronter un ennemi
        //foreach (var warrior in otherWarriorList)
        //{
        //    if (Vector3.Distance(transform.position, warrior.transform.position) < detectionRange && target.CompareTag("Spawner")) // a portée
        //    {
        //        target = warrior.gameObject;
        //    }

        //}

    }

    public void CheckMustHide()
    {
        // esquive le tir adverse && si il est pas trop éloigner
        if (target != null && target.CompareTag("Player") && Vector3.Distance(transform.position, target.transform.position) <= offsetToHideDistance)
        {
            Vector3 direction = transform.position - target.transform.position;
            direction.Normalize();

            if (player.GetBoolAttackDistance() && Vector3.Dot(direction, target.transform.forward) >= 0.85f)
            {
                toHide = true;
                state = State.ToHide;
            }
        }
        else if (target != null && target.CompareTag("Warrior") && Vector3.Distance(transform.position, target.transform.position) <= offsetToHideDistance)
        {
            Vector3 direction = transform.position - target.transform.position;
            direction.Normalize();

            if (target.GetComponent<BaseScriptIA>().GetBoolAttackDistance() && Vector3.Dot(direction, target.transform.forward) >= 0.85f)
            {
                toHide = true;
                state = State.ToHide;
            }
        }
    }

    virtual protected void ToHide()
    {
        if (toHide)
        {
            eqs.ActiveSquareDodgeEQS();
            hideOut = eqs.SetPosSquare();
            if(agent.enabled)
            {
                agent.SetDestination(hideOut);
            }
            
            eqs.ClearEQSList();
            toHide = false;
        }

        if (Vector3.Distance(transform.position, hideOut) <= 10.0f)
        {
            if (target.CompareTag("Player") && player.GetBoolAttackDistance() && Vector3.Distance(transform.position, target.transform.position) <= offsetToHideDistance ||
                target.CompareTag("Warrior") && target.GetComponent<BaseScriptIA>().GetBoolAttackDistance() &&
                Vector3.Distance(transform.position, target.transform.position) <= offsetToHideDistance)
            {
                if (timerHide < 2.0f)
                {
                    timerHide += 0.1f;
                }
                
            }

            timerHide -= Time.deltaTime;

            int noHideOutCount = 0;

            for (int i = 0; i < objObstacleList.Count; i++)
            {
                if (Vector3.Distance(transform.position, objObstacleList[i].transform.position) <= 10f)
                {
                    noHideOutCount++;
                }
            }

            if (noHideOutCount == 0)
            {
                state = State.None;

                 timerHide = 2f;
                
            }
            else
            {
                if (timerHide <= 0)
                {
                    state = State.None;

                    timerHide = 2f;
                    
                }
            }
        }
        else
        {
            agent.SetDestination(hideOut);
        }

    }

    virtual protected void Attack()
    {
        if (target == null)
        {
            HandleNoTarget();
            return;
        }

        // Check équipe alliée
        if (target.CompareTag("Spawner") && target.TryGetComponent(out Spawner spawner))
        {
            if (spawner.GetIdTeam() == idTeam)
            {
                ChangeTarget();
                return;
            }
        }

        float distToTarget = Vector3.Distance(transform.position, target.transform.position);

        // Si trop loin pour attaquer
        if (distToTarget > distanceAttack && !attack)
        {
            MoveTowardTarget();

            if (distToTarget <= offsetToHideDistance)
            {
                TryToHideFromTarget();
            }

            return;
        }

        // Stopper l'agent si en position d'attaque
        if (agent.enabled) agent.isStopped = true;

        HandleAttackTiming(distToTarget);
    }

    virtual protected void MoveTowardTarget()
    {
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(target.transform.position);
        }
    }

    virtual protected void TryToHideFromTarget()
    {
        if (target.CompareTag("Player") && player.GetBoolAttackDistance())
        {
            toHide = true;
            state = State.ToHide;
        }
        else if (target.CompareTag("Warrior") && target.TryGetComponent(out BaseScriptIA enemyIA) && enemyIA.GetBoolAttackDistance())
        {
            toHide = true;
            state = State.ToHide;
        }
    }

    virtual protected void HandleAttackTiming(float distToTarget)
    {
        if (!attack)
            timerAttack += Time.deltaTime;

        if (timerAttack >= rateAttack)
        {
            if (distToTarget > distanceAttack)
            {
                state = State.Move;
                timerAttack = 0;
                return;
            }

            endAttack = false;
            attack = true;
            timerAttack = 0;
            anim.SetTrigger("Attack");
        }
    }

    virtual protected void HandleNoTarget()
    {
        if (agent.enabled)
            state = State.Move;
        else
            state = State.Explode;
    }

    virtual protected void Dodge()
    {
        timerState -= Time.deltaTime;

        if(!agent.enabled)
        {
            state = State.Explode;
            return;
        }

        if (!isDodge)
        {
            isDodge = true;
            eqs.ActiveSquareDodgeEQS();
            dodgePosition = eqs.SetPosSquare();
            agent.SetDestination(dodgePosition);
            eqs.ClearEQSList();

            NavMeshHit hit;
            if (NavMesh.SamplePosition(dodgePosition, out hit, 10, NavMesh.AllAreas))
            {
               
            }
            else
            {
                state = State.Choice;
            }
        }

        if(timerState <= 0)
        {
            state = State.None;
            timerState = 6.0f;
            isDodge = false;
            if (agent.enabled)
            {
                agent.SetDestination(target.transform.position);
            }
            return;
        }

        if (Vector3.Distance(transform.position, dodgePosition) <= 1.0f)
        {
            state = State.None;
            isDodge = false;
            if (agent.enabled)
            {
                agent.SetDestination(target.transform.position);
            }
            timerState = 6.0f;
        }
        else
        {
            if(agent.enabled)
            {
                agent.isStopped = false;
                agent.SetDestination(dodgePosition);
            }
          
        }

    }

    virtual protected void AttackDistance()
    {
        agent.isStopped = true;

        if (!attackDistance)
        {
            attackDistance = true;
            Vector3 spawnPosition = transform.position;
            spawnPosition.y += 1;
            spawnPosition += transform.forward;

            GameObject obj = Instantiate(energyBallPrefab, spawnPosition, transform.rotation);
            EnergyBallScript ball = obj.GetComponent<EnergyBallScript>();
            ball.parent = transform.gameObject;
        }

        state = State.None;
        attackDistance = false;

    }

    virtual protected void Dead()
    {
        if (!isDead)
        {
            isDead = true;

            //if(healthBar != null)
            //{
            //    healthBar.gameObject.SetActive(false);
            //}

            healthBar.fillImage.fillAmount = 0;
           
            DesactiveWarrior();
            gameObject.SetActive(false);
        }
       
    }

    protected void Choice()
    {
        if (firstChoice)
        {
            state = State.Attack;
            firstChoice = false;
            return;
        }

        for (int i = 0; i < tree.GetRootNode().childrenList.Count; i++)
        {
            tree.GetRootNode().childrenList[i].states = Node.States.Failed;
        }

        tree.Tree();


    }

    protected void Explode()
    {
        timerState -= Time.deltaTime;

        if(transform.localPosition.y < -10)
        {
            transform.localPosition += new Vector3(0, 100, 0);
        }

        if (timerState <= 0)
        {
            stopForce = true;
            ResetVariableExplode();
            state = State.Move;
        }

        agent.enabled = false;
        stopLook = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        CapsuleCollider collider = GetComponent<CapsuleCollider>();

        collider.isTrigger = false;

        if (Vector3.Distance(transform.position, posAfterBlast) >= 6 && !stopForce)
        {
            stopForce = true;
        }

        if (!stopForce)
        {
            //rb.AddRelativeForce(transform.up * powerForce * Time.deltaTime, ForceMode.Impulse);
            transform.position += transform.up /** powerForce */* Time.deltaTime;
            rb.AddRelativeForce(-transform.forward * powerForce * Time.deltaTime, ForceMode.Impulse);
        }

        if (stopForce)
        {
            rb.useGravity = true;
        }

        if(agent.isOnNavMesh && stopForce)
        {
            ResetVariableExplode();
            state = State.Move;
        }
    }

    protected void ResetVariableExplode()
    {
        agent.enabled = true;
        agent.isStopped = false;
        stopLook = false;
        timerState = 6.0f;

        Rigidbody rb = GetComponent<Rigidbody>();
        CapsuleCollider collider = GetComponent<CapsuleCollider>();

        collider.isTrigger = true;
        stopForce = false;

        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        state = State.Move;
        agent.SetDestination(target.transform.position);
    }

    virtual public void UpdateState()
    {
        switch (state)
        {
            case State.None:
                DoNothing();
                break;
            case State.Move:
                Move();
                break;
            case State.Attack:
                Attack();
                break;
            case State.Dead:
                Dead();
                break;
            case State.Dodge:
                Dodge();
                break;
            case State.ToHide:
                ToHide();
                break;
            case State.Explode:
                Explode();
                break;
            case State.Choice:
                Choice();
                break;
            default:

                break;
        }
    }

    protected void UpdateUI()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Terrain") && stopForce /*&& Vector3.Distance(transform.position, posAfterBlast) >= 1*/)
        {
            ResetVariableExplode();
            state = State.Move;
        }
        else if(collision.gameObject.CompareTag("Spawner") && stopForce)
        {
            transform.position = collision.gameObject.GetComponent<Spawner>().PosToSpawn.transform.position;
        }
    }

}
