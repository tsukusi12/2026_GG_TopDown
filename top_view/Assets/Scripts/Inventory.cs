
using TMPro;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public TMP_Text fruitText;
    public TMP_Text flowerText;

    public int fruits
    {
        get { return GameData.fruits; }
    }

    public int flowers
    {
        get { return GameData.flowers; }
    }

    void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (fruitText != null)
            fruitText.text = "과일 " + GameData.fruits;

        if (flowerText != null)
            flowerText.text = "꽃 " + GameData.flowers;
    }

    public void AddFruit()
    {
        GameData.fruits++;
        Refresh();
    }

    public void AddFlower()
    {
        GameData.flowers++;
        Refresh();
    }

    
    public bool RemoveFruit(int amount)
    {
        if (GameData.fruits < amount)
            return false;

        GameData.fruits -= amount;
        Refresh();

        return true;
    }

    
    public bool RemoveFlower(int amount)
    {
        if (GameData.flowers < amount)
            return false;

        GameData.flowers -= amount;
        Refresh();

        return true;
    }
}
