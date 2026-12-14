
using UnityEngine;
using TMPro;

public class QuestTextUI : MonoBehaviour
{
    public TMP_Text questText;

    void Start()
    {
    
        RefreshQuestText();
    }

    
    public void SetQuestText(string newText)
    {
        GameData.currentQuestText = newText;

        RefreshQuestText();
    }

   
    public void RefreshQuestText()
    {
        if (questText == null)
        {
            questText = GetComponent<TMP_Text>();
        }

        questText.text = GameData.currentQuestText;
    }
}
