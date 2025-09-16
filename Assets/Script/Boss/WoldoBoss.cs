using UnityEngine;
using UnityEngine.AI;
using System.Linq;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;

public class WoldoBoss : BaseScriptIA
{
    private int score = 0;
    private const int inputSize = 4;
    private const int hiddenSize = 5;
    private const int outputSize = 4;

    private float[] inputLayer;
    private float[] hiddenLayer;
    private float[] outputLayer;

    private float[,] weightsInputHidden;
    private float[,] weightsHiddenOutput;

    private float[] biasHidden;
    private float[] biasOutput;

    private bool targetDoAttack = false;
    private int previousLife;

    private float learningRate = 0.01f;

    private float timerGetInputNeural = 1.0f;
    private bool GetInputNeural = false;

    private bool trainingScene = false;

    public Canvas canvasEndScreen;
    public TextMeshProUGUI VictoryText;

    void Start()
    {
        if (SceneManager.GetSceneByName("TrainingScene").IsValid())
        {
            trainingScene = true;
            idTeam = 99;

        }

        life = 700;
        maxLife = 700;

        state = State.Nothing;

        anim = GetComponent<Animator>();

        eqs = GetComponent<EQS>();
        player = FindAnyObjectByType<Player>();

        if (trainingScene)
        {
            if (player == null)
            {
                target = FindAnyObjectByType<General>().gameObject;
            }
            else
            {
                target = player.gameObject;
            }
        }

        agent = GetComponent<NavMeshAgent>();
        agent.stoppingDistance = distanceAttack;

        objObstacleList = FindAnyObjectByType<CameraFPS>().TreeList;
        targetSpawnerList = FindObjectsByType<Spawner>(FindObjectsSortMode.None).ToList();
        cleanListSpawner();

        bossManager = FindAnyObjectByType<BossManager>();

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

        // reseau de neuronne

        inputLayer = new float[inputSize];
        hiddenLayer = new float[hiddenSize];
        outputLayer = new float[outputSize];

        weightsInputHidden = new float[inputSize, hiddenSize]
        {
         {181.80f,-29.61f,46.11f,-246.61f,-52.32f },
         { -19.10f,195.83f,-87.80f,-108.57f,-112.82f},
         {-181.63f,22.68f,-42.60f,242.79f,47.90f },
         {-2.33f,-4.37f,-4.75f,0.21f,5.86f }
        };
        weightsHiddenOutput = new float[hiddenSize, outputSize]
        {
          { 0.31f,-3.68f,0.72f,-3.71f },
           { -4.42f,1.98f,2.44f,-2.08f },
           { 2.35f,-0.37f,-2.77f,-1.63f},
           { -1.42f,1.28f,-5.98f,0.49f},
           { 0.07f,-5.90f,-2.43f,5.02f}
        };

        biasHidden = new float[hiddenSize] { 2.288678f, -3.750958f, 3.724518f, 0.3074381f, -4.296045f };
        biasOutput = new float[outputSize] { -0.1598888f, -1.035543f, -0.8328947f, -0.1391666f };


        menu = FindAnyObjectByType<MenuGame>();
        agent.SetDestination(target.transform.position);

        cleanListOtherWarrior();

        audioSource = GetComponent<AudioSource>();

        isActive = true;
    }

    private float Sigmoid(float x)
    {
        return 1 / (1 + (float)Mathf.Exp(-x));
    }

    private float SigmoidDerivative(float x)
    {
        return x * (1 - x);
    }

    public void FeedForward(float[] inputs)
    {
        // Entrée dans la couche cachée
        for (int i = 0; i < hiddenSize; i++)
        {
            hiddenLayer[i] = 0;
            for (int j = 0; j < inputSize; j++)
            {
                hiddenLayer[i] += inputs[j] * weightsInputHidden[j, i];
            }
            hiddenLayer[i] += biasHidden[i];
            hiddenLayer[i] = Sigmoid(hiddenLayer[i]);
        }

        // Entrée dans la couche de sortie
        for (int i = 0; i < outputSize; i++)
        {
            outputLayer[i] = 0;
            for (int j = 0; j < hiddenSize; j++)
            {
                outputLayer[i] += hiddenLayer[j] * weightsHiddenOutput[j, i];
            }
            outputLayer[i] += biasOutput[i];
            outputLayer[i] = Sigmoid(outputLayer[i]);
        }
    }

    public int GetAction()
    {
        // La sortie la plus élevée détermine l'action
        int action = 0;
        float maxOutput = outputLayer[0];

        for (int i = 1; i < outputSize; i++)
        {
            if (outputLayer[i] > maxOutput)
            {
                maxOutput = outputLayer[i];
                action = i;
            }
        }

        switch (action)
        {
            case 0:
                state = State.Attack;
                break;
            case 1:
                state = State.AttackDistance;
                break;
            case 2:
                state = State.Dodge;
                break;
            case 3:
                state = State.Move;
                break;
            default:
                break;
        }

        return action;
    }

    public void Train(float[] inputs, float[] targetOutputs)
    {
        // Backpropagation
        // Calculer l'erreur de la sortie
        float[] outputErrors = new float[outputSize];
        for (int i = 0; i < outputSize; i++)
        {
            outputErrors[i] = targetOutputs[i] - outputLayer[i];
        }

        // Calculer l'erreur de la couche cachée
        float[] hiddenErrors = new float[hiddenSize];
        for (int i = 0; i < hiddenSize; i++)
        {
            hiddenErrors[i] = 0;
            for (int j = 0; j < outputSize; j++)
            {
                hiddenErrors[i] += outputErrors[j] * weightsHiddenOutput[i, j];
            }
        }

        // Mettre à jour les poids et les biais de la couche de sortie
        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                weightsHiddenOutput[i, j] += learningRate * outputErrors[j] * hiddenLayer[i];
            }
        }

        for (int i = 0; i < outputSize; i++)
        {
            biasOutput[i] += learningRate * outputErrors[i];
        }

        // Mettre à jour les poids et les biais de la couche cachée
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                weightsInputHidden[i, j] += learningRate * hiddenErrors[j] * inputs[i];
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            biasHidden[i] += learningRate * hiddenErrors[i];
        }
    }

    override public void TakeDamage(int _dammage)
    {
        life -= _dammage;
        Score("-");

        audioSource.time = 0;
        audioSource.clip = damageSound;
        audioSource.Play();

        if (state != State.Explode)
        {
            state = State.TakeDamage;

            anim.ResetTrigger("Damage");
            anim.SetTrigger("Damage");
        }

        if (agent != null && agent.isOnNavMesh)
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

    public void Score(string _operator)
    {
        if (_operator == "+")
        {
            score++;
        }
        else if (_operator == "-")
        {
            score--;
        }
    }

    protected override void Attack()
    {
        if (agent.enabled)
        {
            agent.isStopped = true;
        }
        else
        {
            state = State.Explode;
        }

        if (!attack)
        {
            attack = true;
            anim.SetTrigger("Attack");
        }
    }

    protected override void AttackDistance()
    {
        if (!attackDistance)
        {
            attackDistance = true;

            if (agent.enabled)
            {
                agent.isStopped = true;
            }


            Vector3 spawnPosition = transform.position;
            spawnPosition.y += 1;
            spawnPosition += transform.forward;

            GameObject go = Instantiate(energyBallPrefab, spawnPosition, transform.rotation);
            go.GetComponent<EnergyBallScript>().activedByNoviceWarrior = true;
            EnergyBallScript ball = go.GetComponent<EnergyBallScript>();
            ball.parent = transform.gameObject;

            state = State.Nothing;
            attackDistance = false;
        }
    }

    protected override void Dodge()
    {
        if (!isDodge)
        {
            if(agent.enabled)
            {
                agent.isStopped = false;
            }
           
            isDodge = true;
            eqs.ActiveSquareDodgeEQS();
            // transform.position = eqs.SetPosSquare();
            dodgePosition = eqs.SetPosSquare();
            agent.SetDestination(dodgePosition);
            eqs.ClearEQSList();
        }

        state = State.Nothing;
        isDodge = false;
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
            anim.SetTrigger("Dead");
            // gameObject.SetActive(false);
        }

    }
    public void EndAnimDead()
    {
      string  path = Application.persistentDataPath + "/PlayerID.txt";

        using (StreamWriter writer = new StreamWriter(path, false))
        {
            player.gold += 100;
            writer.WriteLine(player.gold);
            writer.WriteLine(player.WeaponID);
            writer.Close();
        }

        SceneManager.LoadScene(0);
    }

    public override void UpdateState()
    {
        if (menu != null && menu.pause)
        {
            agent.ResetPath();
            return;
        }

        switch (state)
        {
            case State.Move:
                //  Move();
                break;
            case State.Attack:
                Attack();
                break;
            case State.AttackDistance:
                AttackDistance();
                break;
            case State.Dodge:
                TargetMissAttack();
                Dodge();
                break;
            case State.ToHide:
                ToHide();
                break;
            case State.Explode:
                Explode();
                break;
            case State.Dead:
                Dead();
                break;
            case State.TakeDamage:

                break;
            default:
                break;
        }
    }

    private void TargetMissAttack()
    {
        if (!targetDoAttack &&
           target.GetComponent<Player>() != null &&
           target.GetComponent<Player>().GetBoolAttack())
        {
            targetDoAttack = true;
            previousLife = life;
        }

        if (targetDoAttack &&
            target.GetComponent<Player>() != null &&
            !target.GetComponent<Player>().GetBoolAttack())
        {
            targetDoAttack = false;

            if (previousLife < life)
            {
                Score("-");
            }
            else
            {
                Score("+");
            }
        }
    }

    // Fonction pour calculer l'erreur (par exemple l'erreur quadratique moyenne)
    float CalculateError(float[] target)
    {
        float error = 0f;
        for (int i = 0; i < target.Length; i++)
        {
            error += Mathf.Pow(target[i] - outputLayer[i], 2); // Erreur quadratique
        }
        return error / target.Length;
    }

    // Exemple d'entrée: Distance , Cible attaque  , tres longue distance , cible attaque distance
    float[] inputs = new float[inputSize];

    // Exemple de sortie attendue: [0, 1, 0 , 0] attaque , Attaque à distance , esquive , move
    float[] expectedOutput = new float[outputSize] { 0, 0, 0, 0 };
    private void GetInputAndOutput()
    {
        for (int i = 0; i < expectedOutput.Length; i++)
        {
            expectedOutput[i] = 0;
        }

        // entrée distance
        if (target != null && Vector3.Distance(transform.position, target.transform.position) <= 3f)
        {
            inputs[0] = 1;
        }
        else
        {
            inputs[0] = 0;
        }

        if (target != null && !target.CompareTag("Spawner"))
        {
            if (target.GetComponent<Player>() != null && target.GetComponent<Player>().GetBoolAttack() ||
                target.GetComponent<BaseScriptIA>() != null && target.GetComponent<BaseScriptIA>().GetBoolAttack())
            {
                Vector3 toSelf = transform.position - target.transform.position;
                toSelf.Normalize();

                if (Vector3.Dot(toSelf, target.transform.forward) <= -0.5f)
                {
                    // Tu es derrière la cible
                    inputs[1] = 0;
                }
                else
                {
                    if (Vector3.Distance(transform.position, target.transform.position) >= 5 && Vector3.Distance(transform.position, target.transform.position) <= 10.0f)
                    {
                        inputs[1] = 1;
                    }
                    else if(Vector3.Distance(transform.position, target.transform.position) <= 5)
                    {
                        inputs[1] = 1;
                    }
                }

               
            }
            else
            {
                inputs[1] = 0;
            }

            if (target.GetComponent<Player>() != null && target.GetComponent<Player>().GetBoolAttackDistance() ||
                target.GetComponent<BaseScriptIA>() != null && target.GetComponent<BaseScriptIA>().GetBoolAttackDistance())
            {
                inputs[3] = 1;
            }
            else
            {
                inputs[3] = 0;
            }
        }
        else if(target != null && target.CompareTag("Spawner"))
        { 
            inputs[1] = 0; 
        }

        //longue distance
        if (target != null && Vector3.Distance(transform.position, target.transform.position) >= distanceAttack)
        {
            inputs[2] = 1;
        }
        else
        {
            inputs[2] = 0;
        }

        // sortie esperer
        if (inputs[2] == 1)
        {
            if (inputs[1] == 1)
            {
                expectedOutput[(int)State.Attack] = 0;
                expectedOutput[(int)State.Dodge] = 0;
                expectedOutput[(int)State.AttackDistance] = 1;
                expectedOutput[(int)State.Move] = 0;
            }
            else
            {
                expectedOutput[(int)State.Attack] = 0;
                expectedOutput[(int)State.Dodge] = 0;
                expectedOutput[(int)State.AttackDistance] = 0;
                expectedOutput[(int)State.Move] = 1;
            }
        }
        else
        {
            if (inputs[0] == 1)
            {
                if (inputs[1] == 1)
                {
                    expectedOutput[(int)State.Attack] = 0;
                    expectedOutput[(int)State.Dodge] = 1;
                    expectedOutput[(int)State.AttackDistance] = 0;
                    expectedOutput[(int)State.Move] = 0;
                }
                else if (inputs[3] == 1)
                {
                    expectedOutput[(int)State.Attack] = 0;
                    expectedOutput[(int)State.Dodge] = 0;
                    expectedOutput[(int)State.AttackDistance] = 1;
                    expectedOutput[(int)State.Move] = 0;
                }
                else
                {
                    expectedOutput[(int)State.Attack] = 1;
                    expectedOutput[(int)State.Dodge] = 0;
                    expectedOutput[(int)State.AttackDistance] = 0;
                    expectedOutput[(int)State.Move] = 0;
                }
            }
            else
            {
                if (inputs[3] == 1)
                {
                    expectedOutput[(int)State.Attack] = 0;
                    expectedOutput[(int)State.Dodge] = 0;
                    expectedOutput[(int)State.AttackDistance] = 0;
                    expectedOutput[(int)State.Move] = 1;
                }
                else
                {
                    expectedOutput[(int)State.Attack] = 0;
                    expectedOutput[(int)State.Dodge] = 0;
                    expectedOutput[(int)State.AttackDistance] = 1;
                    expectedOutput[(int)State.Move] = 0;
                }

            }
        }
    }

    void Update()
    {

        if(life <= 0 && state != State.Dead && state != State.Debug)
        {
            state = State.Dead;
        }

        if (transform.position.y < -100)
        {
            transform.position = bossManager.transform.position;
            ResetVariableExplode();
        }


        if (!bossManager.endGame)
        {
            anim.SetFloat("Velocity", agent.velocity.magnitude);

            UpdateUI();
            UpdateState();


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

            if (life <= 0 && state != State.Debug)
            {
                if (!canvasEndScreen.gameObject.activeSelf)
                {
                    canvasEndScreen.gameObject.SetActive(true);
                    VictoryText.gameObject.SetActive(true);
                }
                state = State.Dead;
                bossManager.endGame = true;
                return;
            }

            if (target != null && !stopLook)
            {
                transform.LookAt(target.transform);
            }

            if (!GetInputNeural && state != State.Explode)
            {
                timerGetInputNeural -= Time.deltaTime;
            }

            if (menu != null && menu.pause)
            {
                agent.ResetPath();
                return;
            }

            if (!trainingScene && timerGetInputNeural <= 0 && target != null && state != State.ToHide && state != State.Explode /*&& state != State.TakeDamage*/)
            {
                GetInputAndOutput();
                FeedForward(inputs);

                int action = GetAction();  // Obtenir l'action
                timerGetInputNeural = 0.5f;
            }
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

