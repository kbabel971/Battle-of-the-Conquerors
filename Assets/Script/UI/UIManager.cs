using NUnit.Framework;using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject healthBarPrefab;
    public Transform healthBarParent;
    public List<GameObject> healthBarList = new List<GameObject>();
    

    private void Awake()
    {
        Instance = this;
    }

    public HealthBarUI CreateHealthBar(Transform target)
    {
        GameObject obj = Instantiate(healthBarPrefab, healthBarParent);
        healthBarList.Add(obj);
        HealthBarUI ui = obj.GetComponent<HealthBarUI>();
        ui.Init(target);
        return ui;
    }
}
