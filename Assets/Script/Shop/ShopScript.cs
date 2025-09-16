using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI goldText;
    private int gold;
    int WeaponID;
    private int price = 5000;
    bool createFile = false;
    bool createFile2 = false;

    [SerializeField] private List<TextMeshProUGUI> buttonsText = new List<TextMeshProUGUI>();

    string pathPlayer;
    string pathPlayerInventory;
    private void Awake()
    {
        pathPlayer = Application.persistentDataPath + "/PlayerID.txt";
        pathPlayerInventory = Application.persistentDataPath + "/PlayerInventory.txt";

        if (!File.Exists(pathPlayer))
        {
            File.Create(pathPlayer);
            createFile = true;
        }

        if (!File.Exists(pathPlayerInventory))
        {
            File.Create(pathPlayerInventory);
            createFile2 = true;
        }
    }
    void Start()
    {

        if (createFile)
        {
            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                gold = 0;
                WeaponID = 0;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

        if (createFile2)
        {
            using (StreamWriter writer = new StreamWriter(pathPlayerInventory, false))
            {
                WeaponID = 0;

                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

       string[] lines = File.ReadAllLines(pathPlayer);

        gold = int.Parse(lines[0]);
        WeaponID = int.Parse(lines[1]);

        string[] linesInventory = File.ReadAllLines(pathPlayerInventory);

        if(linesInventory.Length > 1)
        {
            for (int i = 0; i < linesInventory.Length - 1; i++)
            {
                buttonsText[i].text = "BUY";
            }
        }
    }

    public void BuyGoldSword()
    {
        string[] lines = File.ReadAllLines(pathPlayerInventory);
        int index = 0;
        int result;

        for (int i = 0; i < lines.Length; i++)
        {
            if (int.TryParse(lines[i], out result))
            {
                index = result;
            }

            if(index == 1)
            {
                return;
            }
        }

        if (gold >= price)
        {
            gold -= price;
            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                WeaponID = 1;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }

            using (StreamWriter writer = new StreamWriter(pathPlayerInventory, true))
            {
                WeaponID = 1;

                writer.WriteLine(WeaponID);
                writer.Close();
            }

            buttonsText[0].text = "BUY";
        }


    }

    public void BuyPropellingSword()
    {
        string[] lines = File.ReadAllLines(pathPlayerInventory);
        int index = 0;
        int result;

        for (int i = 0; i < lines.Length; i++)
        {
            if (int.TryParse(lines[i], out result))
            {
                index = result;
            }

            if (index == 2)
            {
                return;
            }
        }

        if (gold >= price)
        {
            gold -= price;
            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                WeaponID = 2;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }

            using (StreamWriter writer = new StreamWriter(pathPlayerInventory, true))
            {
                WeaponID = 2;

                writer.WriteLine(WeaponID);
                writer.Close();
            }

            buttonsText[1].text = "BUY";
        }
    }

    public void BuyManipulatorSword()
    {
        string[] lines = File.ReadAllLines(pathPlayerInventory);
        int index = 0;
        int result;

        for (int i = 0; i < lines.Length; i++)
        {
            if (int.TryParse(lines[i], out result))
            {
                index = result;
            }

            if (index == 3)
            {
                return;
            }
        }

        if (gold >= price)
        {
            gold -= price;
            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                WeaponID = 3;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }

            using (StreamWriter writer = new StreamWriter(pathPlayerInventory, true))
            {
                WeaponID = 3;

                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

        buttonsText[2].text = "BUY";
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene(0);
    }
    private void LateUpdate()
    {
        goldText.text = "Gold : " + gold;

        if (Input.GetKeyDown(KeyCode.P))
        {
            gold += 5000;

            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                WeaponID = 1;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }
    }
}
