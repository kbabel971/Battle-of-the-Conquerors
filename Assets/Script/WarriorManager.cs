using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WarriorManager : MonoBehaviour
{
    public List<BaseScriptIA> warriorListT1 = new List<BaseScriptIA>();
    public List<BaseScriptIA> warriorListT2 = new List<BaseScriptIA>();
    public List<BaseScriptIA> allWarriorList = new List<BaseScriptIA>();
    private Player player;
    public bool TrainScene = false;

    private UIManager uiManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<Player>();

      //  allWarriorList = FindObjectsByType<BaseScriptIA>(FindObjectsSortMode.None).ToList();

        uiManager = GetComponentInChildren<UIManager>();

        StartCoroutine(UpdateWarriorMoveCoroutine());
        StartCoroutine(VisibilityCheckCoroutine());

        if(!TrainScene)
        {
            foreach (var warrior in allWarriorList)
            {
                // Attache la barre de vie
                HealthBarUI bar = UIManager.Instance.CreateHealthBar(warrior.transform);

                // Linker la barre à l’ennemi
                warrior.GetComponent<BaseScriptIA>().SetHealthBar(bar);
            }
        }
        else
        {
            allWarriorList = FindObjectsByType<BaseScriptIA>(FindObjectsSortMode.None).ToList();
        }
        
    }

    // name a utiliser : "Spawner" ou "Warrior"
    public void UpdateList()
    {
        foreach (var warrior in allWarriorList)
        {
            if(warrior.isActive)
            {
                warrior.cleanListOtherWarrior();
            }
        }
    }

    IEnumerator UpdateWarriorMoveCoroutine()
    {
        Vector3 currentTargetPos = Vector3.zero;

        while (true)
        {
            for (int i = 0; i < allWarriorList.Count; i++)
            {
               
                if (allWarriorList[i].GetTarget() != null)
                {
                    currentTargetPos = allWarriorList[i].GetTarget().transform.position;
                }
                
               
                if (allWarriorList[i].GetTarget() != null && allWarriorList[i].GetState() == BaseScriptIA.State.Move &&
               Vector3.Distance(allWarriorList[i].GetTarget().transform.position, allWarriorList[i].transform.position) >= allWarriorList[i].GetDistanceAttack() &&
               Vector3.Distance(currentTargetPos, allWarriorList[i].LastTargetPos) > 0.5f)
                {
                    if(allWarriorList[i].GetAgent() != null && allWarriorList[i].GetAgent().isOnNavMesh)
                    {
                        allWarriorList[i].GetAgent().SetDestination(allWarriorList[i].GetTarget().transform.position);
                    }

                    allWarriorList[i].LastTargetPos = currentTargetPos;
                }

                if (i % 10 == 0)
                {
                    yield return null;
                }
            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator VisibilityCheckCoroutine()
    {
        while (true)
        {
            Camera cam = Camera.main;

            foreach (BaseScriptIA warrior in allWarriorList)
            {
                //if(Vector3.Distance(warrior.transform.position,player.transform.position) >= 5)
                //{
                //    Vector3 viewportPos = cam.WorldToViewportPoint(warrior.transform.position);

                //    bool isVisibleNow = viewportPos.z > 0 &&
                //                        viewportPos.x > 0 && viewportPos.x < 1 &&
                //                        viewportPos.y > 0 && viewportPos.y < 1;

                //    if (warrior.isCurrentlyVisible != isVisibleNow)
                //    {
                //        if (warrior.meshRenderer != null)
                //        {
                //            warrior.meshRenderer.SetActive(isVisibleNow);
                //        }

                //        warrior.isCurrentlyVisible = isVisibleNow;
                //    }
                //}

                if (Vector3.Distance(warrior.transform.position, player.transform.position) <= 50)
                {
                    //Vector3 viewportPos = cam.WorldToViewportPoint(warrior.transform.position);

                    //bool isVisibleNow = viewportPos.z > 0 &&
                    //                    viewportPos.x > 0 && viewportPos.x < 1 &&
                    //                    viewportPos.y > 0 && viewportPos.y < 1;

                    //if (warrior.isCurrentlyVisible != isVisibleNow)
                   // {
                        if (warrior.meshRenderer != null)
                        {
                            warrior.meshRenderer.SetActive(true);
                        }

                        warrior.isCurrentlyVisible = true;
                   // }
                }
                else
                {
                    if (warrior.meshRenderer != null)
                    {
                        warrior.meshRenderer.SetActive(false);
                    }

                    warrior.isCurrentlyVisible = false;
                }

            }

            yield return new WaitForSeconds(0.5f);
        }
    }

    public void EndGame()
    {
        foreach (var warrior in allWarriorList)
        {
            warrior.SetState(BaseScriptIA.State.Debug);
        }
    }

    private float updateInterval = 0.2f;
    private float timer = 0f;

    private int currentIndex = 0;
    private int batchSize = 10;

    void UpdateNextBatch()
    {
        int count = allWarriorList.Count;
        if (count == 0) return;

        int end = Mathf.Min(currentIndex + batchSize, count);

        for (int i = currentIndex; i < end; i++)
        {
            if (allWarriorList[i].GetState() == BaseScriptIA.State.Move)
            {
                allWarriorList[i].Move();
            }
           
        }

        currentIndex += batchSize;
        if (currentIndex >= count)
        {
            currentIndex = 0; // Restart from beginning
        }
    }

    private void UpdateCheckOpponentsIsRange()
    {
        int count = allWarriorList.Count;
        
        for (int i = 0; i < count; i++)
        {
            if (allWarriorList[i].GetState() == BaseScriptIA.State.Move)
            {
                allWarriorList[i].OpponentsIsRange();
                allWarriorList[i].StopMove();
                allWarriorList[i].CheckMustHide();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCheckOpponentsIsRange();

        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            UpdateNextBatch();
        }
    }
}
