using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SpawnTree : MonoBehaviour
{
    [SerializeField] private GameObject tree;
    [SerializeField] private int nbForest;
    [SerializeField] private Vector2Int min_maxTree;
    private Vector3 spawnPos;
    private List<Vector3> spawnList = new List<Vector3>();

   // string path = Application.persistentDataPath + "/SpawnTree.txt";
  //  bool pathExist = true;

    private void Awake()
    {
        TextAsset treeData = Resources.Load<TextAsset>("SpawnTree"); // sans l’extension .txt
        CameraFPS camera = FindAnyObjectByType<CameraFPS>();

        if (treeData == null)
        {
            Debug.LogError("Le fichier SpawnTree.txt est introuvable dans Resources !");
            return;
        }

        string[] lines = treeData.text.Split('\n');

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] parts = line.Trim().Split(';');

            if (parts.Length == 3 &&
                float.TryParse(parts[0], out float x) &&
                float.TryParse(parts[1], out float y) &&
                float.TryParse(parts[2], out float z))
            {
                spawnList.Add(new Vector3(x, y, z));
            }
        }

        foreach (Vector3 pos in spawnList)
        {
            GameObject obj = Instantiate(tree, pos, Quaternion.identity);

            if (camera)
            {
                camera.TreeList.Add(obj.GetComponent<Obstacle>());
            }
        }
    }

    //private void Awake()
    //{
    //    if (!File.Exists(path))
    //    {
    //        File.Create(path);
    //        pathExist = false;
    //    }

    //    int nbTree = Random.Range(min_maxTree.x, min_maxTree.y);
    //    CameraFPS camera = FindAnyObjectByType<CameraFPS>();

    //    if (!pathExist)
    //    {
    //        //int min = 200;
    //        //int max = 900;

    //        //spawnPos.x = Random.Range(min, max);
    //        //spawnPos.z = Random.Range(min, max);
    //        //spawnPos.y = 30;


    //        //RaycastHit hit;

    //        //for (int i = 0; i < nbForest; i++)
    //        //{
    //        //    for (int j = 0; j < nbTree; j++)
    //        //    {
    //        //        GameObject newTree = Instantiate(tree, spawnPos, Quaternion.identity);

    //        //        if (Physics.Raycast(newTree.transform.position, Vector3.down, out hit, 40))
    //        //        {
    //        //            newTree.transform.position = hit.point;
    //        //            spawnList.Add(newTree.transform.position);
    //        //        }

    //        //        spawnPos.x += Random.Range(-6, 6);
    //        //        spawnPos.z += Random.Range(-6, 6);
    //        //        spawnPos.y = 30;
    //        //    }

    //        //    spawnPos.x = Random.Range(min, max);
    //        //    spawnPos.z = Random.Range(min, max);
    //        //}

    //        //StreamWriter writer = new StreamWriter(path, true);

    //        //for (int i = 0; i < spawnList.Count; i++)
    //        //{
    //        //    writer.WriteLine(spawnList[i].x + ";" + spawnList[i].y + ";" + spawnList[i].z);
    //        //}

    //        //writer.Close();
    //    }
    //    else
    //    {
    //        StreamReader reader = new StreamReader(path);

    //        string line;

    //        while ((line = reader.ReadLine()) != null)
    //        {
    //            string[] pos = line.Split(";");

    //            float x = float.Parse(pos[0]);
    //            float y = float.Parse(pos[1]);
    //            float z = float.Parse(pos[2]);

    //            spawnList.Add(new Vector3(x, y, z));
    //        }
    //        reader.Close();

    //        for (int i = 0; i < spawnList.Count; i++)
    //        {
    //            GameObject obj = Instantiate(tree, spawnList[i], Quaternion.identity);

    //            if(camera)
    //            {
    //                camera.TreeList.Add(obj.GetComponent<Obstacle>());
    //            }

    //        }
    //    }
    //}
}
