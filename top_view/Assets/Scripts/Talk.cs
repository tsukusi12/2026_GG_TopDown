
using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public UnityEvent onEnd;

    public GameObject prompt;
    public DialogueBox dialogueBox;

    [Header("퀘스트 설정")]
    public FestivalQuest festivalQuest;
    public FestivalQuest.NPCType npcType;

    public void Say()
    {
        if (festivalQuest != null)
        {
            festivalQuest.PrepareTalk(this, npcType);
        }

        dialogueBox.Open(this);
    }

    public void ChangeTo(Talk next)
    {
        lines = next.lines;
        choice1 = next.choice1;
        choice2 = next.choice2;

        onChoice1 = next.onChoice1;
        onChoice2 = next.onChoice2;
        onEnd = next.onEnd;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            dialogueBox.nearTalk = null;
        }
    }
}
