using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class NoviceWarriorScript : BaseScriptIA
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

    // Fin de l'entrainement 
    private int maxEpochs = 1000; // Nombre maximal d'epochs
    private float threshold = 0.01f; // Seuil d'erreur acceptable
    private int patience = 30; // Nombre d'epochs sans amélioration avant d'arrêter l'entraînement
    private float previousError = float.MaxValue; // Erreur de l'epoch précédent
    private int epochsWithoutImprovement = 0; // Nombre d'epochs sans amélioration
    private int currentEpoch = 0; // Epoch en cours

    // enregistrement des éléments du réseau
    private string[] filePath = new string[4];
    int sizeArrayBias = 2;
    int sizeArrayWeight = 4;

    private bool trainingScene = false;
    private float timeAutoSave = 300.0f;

    int nbFileCreate = 0;

    private void Awake()
    {
        filePath[0] = Path.Combine(Application.persistentDataPath, "biasHiddenData.txt");
        filePath[1] = Path.Combine(Application.persistentDataPath, "biasOutputData.txt");
        filePath[2] = Path.Combine(Application.persistentDataPath, "weightsInputHidden.txt");
        filePath[3] = Path.Combine(Application.persistentDataPath, "weightsHiddenOutput.txt");

        // crée le fichier txt de sauvegarde
        for (int i = 0; i < filePath.Length; i++)
        {
            if (!File.Exists(filePath[i]))
            {
                File.Create(filePath[i]);
            }
            else
            {
                nbFileCreate++;
            }
        }

    }

    void Start()
    {
        if (SceneManager.GetSceneByName("TrainingScene").IsValid())
        {
            trainingScene = true;
            idTeam = 99;

        }

        maxLife = life;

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

        weightsInputHidden = new float[inputSize, hiddenSize];
        weightsHiddenOutput = new float[hiddenSize, outputSize];

        biasHidden = new float[hiddenSize];
        biasOutput = new float[outputSize];


        if (nbFileCreate >= 4)
        {
            biasHidden = ReadArrayFromFile(filePath[0]);
            biasOutput = ReadArrayFromFile(filePath[1]);
            weightsInputHidden = Read2DArrayFromFile(filePath[2]);
            weightsHiddenOutput = Read2DArrayFromFile(filePath[3]);
        }
        else
        {
            // Initialisation des poids et des biais
            RandomizeWeights();
        }


        menu = FindAnyObjectByType<MenuGame>();

        if(target != null)
        {
            agent.SetDestination(target.transform.position);
        }
        

        cleanListOtherWarrior();

        audioSource = GetComponent<AudioSource>();

        isActive = true;
    }

    public void SaveArrayToFile()
    {
        for (int i = 0; i < sizeArrayBias; i++)
        {
            float[] array;

            if (i == 0)
            {
                array = biasHidden;
            }
            else
            {
                array = biasOutput;
            }

            // Ouvrir un StreamWriter pour écrire dans le fichier
            using (StreamWriter writer = new StreamWriter(filePath[i], false)) // false pour écraser le fichier existant
            {
                // Convertir chaque élément du tableau en chaîne de caractères et les écrire dans le fichier
                foreach (float number in array)
                {
                    writer.WriteLine(number);
                }

                writer.Close();
            }

            Debug.Log("Le tableau d'entiers a été enregistré avec succès dans " + filePath[i]);
        }

        for (int i = 2; i < sizeArrayWeight; i++)
        {
            float[,] array = null;

            if (i == 2)
            {
                array = weightsInputHidden;
            }
            else if (i == 3)
            {
                array = weightsHiddenOutput;
            }

            // Ouvrir un StreamWriter pour écrire dans le fichier
            using (StreamWriter writer = new StreamWriter(filePath[i], false)) // false pour écraser le fichier existant
            {
                int rows = array.GetLength(0); // Nombre de lignes
                int cols = array.GetLength(1); // Nombre de colonnes

                // Parcourir le tableau 2D
                for (int j = 0; j < rows; j++)
                {
                    string[] values = new string[cols];

                    for (int k = 0; k < cols; k++)
                    {
                        values[k] = array[j, k].ToString("F2", CultureInfo.InvariantCulture);
                    }

                    string line = string.Join(",", values);
                    writer.WriteLine(line);
                }

                writer.Close();
            }

            Debug.Log("Le tableau d'entiers a été enregistré avec succès dans " + filePath[i]);
        }

    }

    float[,] Read2DArrayFromFile(string _filePath)
    {
        // Lire toutes les lignes du fichier
        string[] lines = File.ReadAllLines(_filePath);

        // Vérifier qu'il y a des données à lire
        if (lines.Length == 0)
        {
            Debug.LogError("Le fichier est vide.");
            return null;
        }

        // Déterminer le nombre de lignes et de colonnes (en supposant que toutes les lignes ont la même longueur)
        int rows = lines.Length;
        int cols = lines[0].Split(',').Length;

        // Créer un tableau 2D pour stocker les données
        float[,] array = new float[rows, cols];

        // Parcourir chaque ligne et remplir le tableau 2D
        for (int i = 0; i < rows; i++)
        {
            // Diviser la ligne par la virgule pour obtenir les valeurs
            string[] values = lines[i].Split(',');

            // Remplir chaque cellule du tableau 2D avec les valeurs lues
            for (int j = 0; j < cols; j++)
            {
                array[i, j] = float.Parse(values[j], CultureInfo.InvariantCulture); // Convertir en double
            }
        }

        return array;

    }

    float[] ReadArrayFromFile(string _filePath)
    {

        // Lire toutes les lignes du fichier
        string[] lines = File.ReadAllLines(_filePath);

        // Vérifier qu'il y a des données à lire
        if (lines.Length == 0)
        {
            Debug.LogError("Le fichier est vide.");
            return null;
        }

        // Créer un tableau 1D pour stocker les données
        float[] array = new float[lines.Length];

        // Parcourir chaque ligne et remplir le tableau 1D
        for (int i = 0; i < lines.Length; i++)
        {
            // Convertir chaque ligne en double
            array[i] = float.Parse(lines[i].Trim()); // Utilise Trim() pour enlever les espaces inutiles
        }

        return array;
    }

    private void RandomizeWeights()
    {
        double rand;
        // Initialisation des poids entre -1 et 1
        for (int i = 0; i < inputSize; i++)
        {
            for (int j = 0; j < hiddenSize; j++)
            {
                rand = Random.Range(-1f, 1.0f);
                weightsInputHidden[i, j] = (float)(rand * 2 - 1);
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            for (int j = 0; j < outputSize; j++)
            {
                rand = Random.Range(-1f, 1.0f);
                weightsHiddenOutput[i, j] = (float)(rand * 2 - 1);
            }
        }

        for (int i = 0; i < hiddenSize; i++)
        {
            rand = Random.Range(-1f, 1.0f);
            biasHidden[i] = (float)(rand * 2 - 1);
        }

        for (int i = 0; i < outputSize; i++)
        {
            rand = Random.Range(-1f, 1.0f);
            biasOutput[i] = (float)(rand * 2 - 1);
        }

        SaveArrayToFile();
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
        if(!trainingScene)
        {
            life -= _dammage;
        }
       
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

        if(!trainingScene)
        {
            life = Mathf.Clamp(life, 0, maxLife);

            // Met à jour la barre de vie
            if (healthBar != null)
            {
                healthBar.SetHealth(life, maxLife);
            }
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
        agent.isStopped = true;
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
            agent.isStopped = true;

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
            healthBar.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }

    }

    protected override void Dodge()
    {
        if (!isDodge)
        {
            agent.isStopped = false;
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
    public override void UpdateState()
    {
        if(menu != null && menu.pause)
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
        if (target != null && Vector3.Distance(transform.position, target.transform.position) <= distanceAttack)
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
                    else if (Vector3.Distance(transform.position, target.transform.position) <= 5)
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

    private void AutoSave()
    {
        timeAutoSave -= Time.deltaTime;

        if (timeAutoSave < 0)
        {
            SaveArrayToFile();
            timeAutoSave = 300.0f;
        }
    }

    void Update()
    {
        if (trainingScene)
        {
            anim.SetFloat("Velocity", agent.velocity.magnitude);

            if (trainingScene)
            {
                AutoSave();
            }
            UpdateUI();
            UpdateState();

            if (target != null && target.CompareTag("Warrior"))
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
            else if(target == this.gameObject)
            {
                target = null;
                ChangeTarget();
            }

            if (life <= 0)
            {
                state = State.Dead;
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

            GetInputAndOutput();
            FeedForward(inputs);

            if (!trainingScene && timerGetInputNeural <= 0 && target != null)
            {
                int action = GetAction();  // Obtenir l'action
              //  Debug.Log("Action choisie: " + action);
                timerGetInputNeural = 1.0f;
            }

           // if (trainingScene)
           // {
                Train(inputs, expectedOutput);

                if (timerGetInputNeural <= 0 && target != null)
                {
                    int action = GetAction();  // Obtenir l'action
                  //  Debug.Log("Action choisie: " + action);
                    timerGetInputNeural = 1.0f;
                }

                // FeedForward et calcul de l'erreur
                float currentError = CalculateError(expectedOutput);

                // Affichage de l'erreur à chaque epoch
                // Debug.Log("Epoch " + currentEpoch + " - Erreur: " + currentError);

                // Vérifier si l'entraînement doit continuer
                if (currentError < threshold)
                {
                    //  Debug.Log("Erreur acceptable atteinte, arrêt de l'entraînement.");
                    return;
                }

                // Vérification de l'amélioration de l'erreur (early stopping)
                if (currentError < previousError)
                {
                    previousError = currentError;
                    epochsWithoutImprovement = 0; // Réinitialiser si l'erreur a diminué
                }
                else
                {
                    epochsWithoutImprovement++; // Compter le nombre d'epochs sans amélioration
                }

                // Si aucune amélioration après plusieurs epochs, on arrête
                if (epochsWithoutImprovement >= patience)
                {
                    // Debug.Log("Arrêt précoce de l'entraînement - Aucune amélioration après " + patience + " epochs.");
                    return;
                }

                // Entraînement du réseau pour l'epoch en cours

                currentEpoch++;

                // Arrêter l'entraînement après un certain nombre d'epochs
                if (currentEpoch >= maxEpochs)
                {
                    // Debug.Log("Nombre maximal d'epochs atteint, arrêt de l'entraînement.");
                    return;
                }
            //}
        }
        else
        {
            if (!bossManager.endGame)
            {
               
                anim.SetFloat("Velocity", agent.velocity.magnitude);

                UpdateUI();
                UpdateState();

                if (life <= 0)
                {
                    state = State.Dead;
                    return;
                }

               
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

                if (target != null && !stopLook)
                {
                    transform.LookAt(target.transform);
                }

                if (!GetInputNeural && state != State.Explode )
                {
                    timerGetInputNeural -= Time.deltaTime;
                }

                if (menu != null && menu.pause)
                {
                    agent.ResetPath();
                    return;
                }

                GetInputAndOutput();

                if (!trainingScene && timerGetInputNeural <= 0 && target != null && state != State.ToHide && state != State.Explode/*&& state != State.TakeDamage*/)
                {
                   
                    FeedForward(inputs);

                    int action = GetAction();  // Obtenir l'action
                  //  Debug.Log("Action choisie: " + action);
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
}
