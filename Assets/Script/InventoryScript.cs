using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InventoryScript : MonoBehaviour
{
   [SerializeField] private List<Texture> SwordImages;
   [SerializeField] private Canvas canvas;
   [SerializeField] private RawImage image;
   [SerializeField] private Button button;

    private List<Button> buttons = new List<Button>();
    private Button lastButtonEquip;
    bool createFile = false;
    bool createFile1 = false;

    string pathPlayer;
    string pathPlayerInventory;

    private void Awake()
    {
        pathPlayer = Application.persistentDataPath + "/PlayerID.txt";
        pathPlayerInventory = Application.persistentDataPath + "/PlayerInventory.txt";

        if (!File.Exists(pathPlayerInventory))
        {
            File.Create(pathPlayerInventory);
            createFile = true;
        }

        if (!File.Exists(pathPlayer))
        {
            File.Create(pathPlayer);
            createFile1 = true;
        }
    }
    void Start()
    {
        if (createFile)
        {
            using (StreamWriter writer = new StreamWriter(pathPlayerInventory, false))
            {
                int WeaponID = 0;

                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

        if (createFile1)
        {
            using (StreamWriter writer = new StreamWriter(pathPlayer, false))
            {
                int WeaponID = 0;
                int gold = 0;

                writer.WriteLine(gold);
                writer.WriteLine(WeaponID);
                writer.Close();
            }
        }

        int weaponIDEquip;

        string[] linesDataPlayer = File.ReadAllLines(pathPlayer);
        weaponIDEquip = int.Parse(linesDataPlayer[1]);

        string[] lines = File.ReadAllLines(pathPlayerInventory);

        Vector3 previousImagePos = canvas.transform.position;
        Vector3 previousButtonPos = canvas.transform.position - Vector3.up * 300;

        List<RawImage> lastImage = new List<RawImage>();
        int index = 0;
        int result;

        for (int i = 0; i < lines.Length; i++)
        {
             if(int.TryParse(lines[i],out result))
            {
                index = result;
            }

            if (index == i)
            {
                for (int j = 0; j < i; j++)
                {
                    if (i > 0)
                    {
                        lastImage[j].GetComponent<RectTransform>().position += Vector3.right * 200;
                    }
                }
               
               RawImage newImage = Instantiate(image,canvas.transform);

               newImage.GetComponent<RectTransform>().position = previousImagePos;
               newImage.texture = SwordImages[i];
               previousImagePos = newImage.GetComponent<RectTransform>().position - Vector3.right * 250;
               lastImage.Add(newImage);

               Button newButton = Instantiate(button, newImage.transform);
               newButton.GetComponent<RectTransform>().position = previousButtonPos;
               previousButtonPos = newButton.GetComponent<RectTransform>().position - Vector3.right * 250;

                newButton.GetComponent<WeaponIdInventory>().ID = i;

                if(newButton.GetComponent<WeaponIdInventory>().ID == weaponIDEquip)
                {
                    newButton.GetComponent<Image>().color = Color.green;
                    lastButtonEquip = newButton;
                }

                buttons.Add(newButton);

               
            }
        }
    }

    public void EquipSword(Button button)
    {
        string[] lines = File.ReadAllLines(pathPlayer);

        int gold = int.Parse(lines[0]);
        int WeaponID;

        using (StreamWriter writer = new StreamWriter(pathPlayer, false))
        {

            WeaponID = button.GetComponent<WeaponIdInventory>().ID;

            writer.WriteLine(gold);
            writer.WriteLine(WeaponID);
            writer.Close();
        }

        buttons[WeaponID].GetComponent<Image>().color = Color.green;
        lastButtonEquip.GetComponent<Image>().color = Color.white;
        lastButtonEquip = buttons[WeaponID];
    }

    public void BackMainMenu()
    {
        SceneManager.LoadScene(0);
    }

}
