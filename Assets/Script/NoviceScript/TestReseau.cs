using UnityEngine;

public class TestReseau : MonoBehaviour
{
    // entrée du réseau
    private float[] input = new float[3];
    private float[] output = new float[3];
    private float[,] weight = new float[3, 2];
    private float[,] weightsInputHidden = new float[3, 2];
    private float[,] weightsHiddenOutput = new float[3, 3];
    private float learningRate = 0.1f;
    private float[] biasHidden = new float[3] { 1.0f, 1.0f, 1.0f };
    private float[] biasOutput = new float[3] { 1.0f, 1.0f, 1.0f };
    float[] hiddenLayer = new float[3];

    private int resultOutput;

    void Start()
    {
        // distance inferieur a 2 => 0 : false , 1 : true
        input[0] = 1.0f;

        // target entrain d'attaquer => 0 : false , 1 : true
        input[1] = 1.0f;

        // non determiner => 0 : false , 1 : true
        input[2] = 0;

        // initialisation poids
        weight[0, 0] = 1.0f;
        weight[0, 1] = 1.0f;

        weight[1, 0] = 1.0f;
        weight[1, 1] = 1.0f;

        weight[2, 0] = 1.0f;
        weight[2, 1] = 1.0f;

        weightsInputHidden[0, 0] = 1.0f;
        weightsInputHidden[0, 1] = 1.0f;

        weightsInputHidden[1, 0] = 1.0f;
        weightsInputHidden[1, 1] = 1.0f;

        weightsInputHidden[2, 0] = 1.0f;
        weightsInputHidden[2, 1] = 1.0f;

        weightsHiddenOutput[0, 0] = 1.0f;
        weightsHiddenOutput[0, 1] = 1.0f;

        weightsHiddenOutput[1, 0] = 1.0f;
        weightsHiddenOutput[1, 1] = 1.0f;

        weightsHiddenOutput[2, 0] = 1.0f;
        weightsHiddenOutput[2, 1] = 1.0f;

        output = FeedForward(input);

        int action = GetActionFromOutputs(output);
        PerformAction(action);
    }

    public float[] FeedForward(float[] inputs)
    {
        // Propagation avant : calculer les activations des couches cachées
        for (int j = 0; j < 2; j++)
        {
            hiddenLayer[j] = 0;
            for (int i = 0; i < 3; i++)
            {
                hiddenLayer[j] += inputs[i] * weightsInputHidden[i, j];
            }
            hiddenLayer[j] += biasHidden[j];
            hiddenLayer[j] = Sigmoid(hiddenLayer[j]); // Fonction d'activation Sigmoid
        }

        // Propagation avant : calculer les sorties
        for (int k = 0; k < 3; k++)
        {
            output[k] = 0;
            for (int j = 0; j < 2; j++)
            {
                output[k] += hiddenLayer[j] * weightsHiddenOutput[j, k];
            }
            output[k] += biasOutput[k];
            output[k] = Sigmoid(output[k]); // Fonction d'activation Sigmoid
        }

        return output;
    }

    public void Train(float[] inputs, float[] targets)
    {
        // Effectuer la propagation avant
        FeedForward(inputs);

        // Calcul de l'erreur
        float[] outputErrors = new float[3];
        for (int i = 0; i < 3; i++)
        {
            outputErrors[i] = targets[i] - output[i];
        }

        // Rétropropagation (ajustement des poids et biais)
        // Erreur sur la couche de sortie
        float[] outputDeltas = new float[3];

        for (int i = 0; i < 3; i++)
        {
            outputDeltas[i] = outputErrors[i] * SigmoidDerivative(output[i]);
        }

        // Erreur sur la couche cachée
        float[] hiddenErrors = new float[2];
        for (int j = 0; j < 2; j++)
        {
            hiddenErrors[j] = 0;

            for (int k = 0; k < 3; k++)
            {
                hiddenErrors[j] += outputDeltas[k] * weightsHiddenOutput[j, k];
            }
        }

        // Mise à jour des poids et biais
        for (int j = 0; j < 2; j++)
        {
            for (int k = 0; k < 3; k++)
            {
                weightsHiddenOutput[j, k] += learningRate * outputDeltas[k] * hiddenLayer[j];
            }
            biasOutput[j] += learningRate * outputDeltas[j];
        }

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 2; j++)
            {
                weightsInputHidden[i, j] += learningRate * hiddenErrors[j] * inputs[i];
            }
            biasHidden[i] += learningRate * hiddenErrors[i];
        }
    }

    int GetActionFromOutputs(float[] outputs)
    {
        // Retourner l'action ayant la probabilité la plus élevée
        float maxProb = outputs[0];
        int action = 0;
        for (int i = 1; i < outputs.Length; i++)
        {
            if (outputs[i] > maxProb)
            {
                maxProb = outputs[i];
                action = i;
            }
        }
        return action;
    }

    void PerformAction(int action)
    {
        switch (action)
        {
            case 0:
                Debug.Log("L'ennemi attaque !");
                break;
            case 1:
                Debug.Log("L'ennemi esquive !");
                break;
            case 2:
                Debug.Log("L'ennemi attaque à distance !");
                break;
        }
    }

    private float Sigmoid(float x)
    {
        return 1 / (1 + (float)Mathf.Exp(-x));
    }

    private float SigmoidDerivative(float x)
    {
        return x * (1 - x);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
