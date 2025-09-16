using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class General : BaseScriptIA
{
    private void Awake()
    {
        player = FindAnyObjectByType<Player>();
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.enabled = false;
        learningMachine = GetComponent<LearningMachine>();
        eqs = GetComponent<EQS>();

        bossManager = FindAnyObjectByType<BossManager>();

        objObstacleList = FindAnyObjectByType<CameraFPS>().TreeList;
        targetSpawnerList = FindObjectsByType<Spawner>(FindObjectsSortMode.None).ToList();
        state = State.Debug;

        maxLife = life;

      //  cleanListSpawner();

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        //player = FindAnyObjectByType<Player>();
        //anim = GetComponent<Animator>();
        //agent = GetComponent<NavMeshAgent>();
        //learningMachine = GetComponent<LearningMachine>();
        //eqs = GetComponent<EQS>();
        //objObstacleList = FindAnyObjectByType<CameraFPS>().TreeList;
        //targetSpawnerList = FindObjectsByType<Spawner>(FindObjectsSortMode.None).ToList();

        //cleanListSpawner();

        //state = State.Debug;
        cleanListOtherWarrior();

        StartCoroutine(CheckTarget());
    }

    public override void ActiveWarrior()
    {
        healthBar.gameObject.SetActive(true);
        isActive = true;
        gameObject.SetActive(true);
        cleanListSpawner();

        ChangeTarget();


        healthBar.fillImage.fillAmount = 1;
        agent.enabled = true;

        life = maxLife;

        if (targetSpawnerList.Count > 0)
        {
            target = targetSpawnerList[0].gameObject;
        }
        else if (otherWarriorList.Count > 0)
        {
            target = otherWarriorList[0].gameObject;
        }
        else
        {
            target = player.gameObject;
            if (target.GetComponent<Player>().GetIdTeam() == idTeam)
            {
                target = null;
            }
        }
        state = State.Move;

        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "SampleScene")
        {
            menu = FindAnyObjectByType<MenuGame>();
        }

        LastTargetPos = target.transform.position;
        agent.SetDestination(target.transform.position);
    }

    public override void DesactiveWarrior()
    {
        healthBar.gameObject.SetActive(false);
        agent.enabled = false;
        state = State.Debug;
        isActive = false;
        timerAttack = 0;
        attack = false;
        endAttack = false;
        attackDistance = false;
        objTouchByWeapon.Clear();
        toHide = false;
        timerHide = 2;
        isDodge = false;
        stopLook = false;
        stopForce = false;

        transform.position = Vector3.zero;
        gameObject.SetActive(false);
    }
    override protected void Attack()
    {
        if (target == null)
        {
            HandleNoTarget();
            return;
        }

        float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);

        // Si la cible est hors de portée de mêlée et l'IA n'est pas déjà en train d'attaquer
        if (distanceToTarget > distanceAttack && !attack)
        {
            MoveTowardTarget();

            // Si assez proche et l'adversaire a une attaque à distance : esquive
            if (distanceToTarget <= offsetToHideDistance)
            {
                TryToHideFromTarget();
            }

            return;
        }

        // Stop si assez proche
        if (agent.enabled && agent.isOnNavMesh)
            agent.isStopped = true;

        // Gérer le cooldown d'attaque
        HandleAttackTiming(distanceToTarget);
    }

    override protected void MoveTowardTarget()
    {
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.SetDestination(target.transform.position);
        }
    }

    override protected void TryToHideFromTarget()
    {
        if (target.CompareTag("Player") && player.GetBoolAttackDistance())
        {
            toHide = true;
            state = State.ToHide;
        }
        else if (target.CompareTag("Warrior") && target.TryGetComponent(out BaseScriptIA enemyIA))
        {
            if (enemyIA.GetBoolAttackDistance())
            {
                toHide = true;
                state = State.ToHide;
            }
        }
    }

    override protected void HandleAttackTiming(float distanceToTarget)
    {
        if (!attack)
            timerAttack += Time.deltaTime;

        if (timerAttack >= rateAttack)
        {
            if (distanceToTarget >= distanceAttack)
            {
                state = State.AttackDistance; // Si l'ennemi est trop loin, passe à l'état tir à distance
                timerAttack = 0;
                return;
            }

            endAttack = false;
            attack = true;
            timerAttack = 0;
            anim.SetTrigger("Attack");
        }
    }

    override protected void HandleNoTarget()
    {
        if (agent.enabled)
            state = State.Move;
        else
            state = State.Explode;
    }

    override protected void Dead()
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
        }

    }

    public override void UpdateState()
    {
        if (menu != null && menu.pause)
        {
            return;
        }

        switch (state)
        {
            case State.None:
                DoNothing();
                break;
            case State.Move:
             //   Move();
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
            case State.AttackDistance:
                AttackDistance();
                break;
            case State.Choice:
                Choice();
                break;
            default:

                break;
        }


    }

    IEnumerator CheckTarget()
    {
        while (true)
        {
            if (target != null && target.CompareTag("Warrior"))
            {
                if (!target.GetComponent<BaseScriptIA>().isActive)
                {
                    target = null;
                    ChangeTarget();
                }
                else if (target.GetComponent<BaseScriptIA>().GetIsDead())
                {
                    target = null;
                    ChangeTarget();
                }
            }
            else if (target != null && target.CompareTag("NoviceWarrior"))
            {
                if (target.GetComponent<BaseScriptIA>().GetIsDead())
                {
                    target = null;
                    ChangeTarget();
                }
            }
            else if (target != null && target.CompareTag("Spawner"))
            {
                if (target.GetComponent<Spawner>().GetIdTeam() == idTeam)
                {
                    target = null;
                    ChangeTarget();
                }
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!bossManager.endGame)
        {

            UpdateUI();

            if (life <= 0)
            {
                state = State.Dead;
            }

            if (target != null && !stopLook)
            {
                transform.LookAt(target.transform);
            }

            UpdateState();
            anim.SetFloat("Velocity", agent.velocity.magnitude);
        }
        else
        {
            if (state != State.Debug)
            {
                state = State.Debug;
                agent.ResetPath();
            }
        }


    }
}
