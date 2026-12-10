using UnityEngine;
using UnityEngine.Events;

public class FestivalQuest : MonoBehaviour
{
    public enum NPCType
    {
        Mayor,
        Berry,
        El
    }

    [Header("촌장 대화")]
    public Talk mayorStart;
    public Talk mayorBusy;
    public Talk mayorEnding;
    public Talk mayorFinished;

    [Header("베리 대화")]
    public Talk berryWaiting;
    public Talk berryOffer;
    public Talk berryProgress;
    public Talk berryReady;
    public Talk berryFinished;

    [Header("엘 대화")]
    public Talk elWaiting;
    public Talk elOffer;
    public Talk elProgress;
    public Talk elReady;
    public Talk elFinished;

    [Header("엔딩 이벤트")]
    public UnityEvent onFestivalEnd;


    public void PrepareTalk(Talk talk, NPCType type)
    {
        Talk next = null;

        switch (type)
        {
            case NPCType.Mayor:

                if (GameData.questStage == 0)
                    next = mayorStart;

                else if (GameData.questStage >= 1 &&
                         GameData.questStage <= 4)
                    next = mayorBusy;

                else if (GameData.questStage == 5)
                    next = mayorEnding;

                else
                    next = mayorFinished;

                break;

            case NPCType.Berry:

                if (GameData.questStage == 0)
                    next = berryWaiting;

                else if (GameData.questStage == 1)
                    next = berryOffer;

                else if (GameData.questStage == 2)
                {
                    if (GameData.fruits >= 3)
                        next = berryReady;
                    else
                        next = berryProgress;
                }

                else
                    next = berryFinished;

                break;

            case NPCType.El:

                if (GameData.questStage < 3)
                    next = elWaiting;

                else if (GameData.questStage == 3)
                    next = elOffer;

                else if (GameData.questStage == 4)
                {
                    if (GameData.flowers >= 3)
                        next = elReady;
                    else
                        next = elProgress;
                }

                else
                    next = elFinished;

                break;
        }

        if (next != null)
            talk.ChangeTo(next);
    }


    public void AcceptMayorQuest()
    {
        if (GameData.questStage == 0)
            GameData.questStage = 1;
    }


    public void AcceptBerryQuest()
    {
        if (GameData.questStage == 1)
            GameData.questStage = 2;
    }


    public void CompleteBerryQuest()
    {
        if (GameData.questStage != 2)
            return;

        Inventory inventory = FindFirstObjectByType<Inventory>();

        if (inventory == null)
        {
            Debug.LogError("Inventory를 찾을 수 없습니다.");
            return;
        }

        if (inventory.RemoveFruit(3))
        {
            GameData.questStage = 3;
            Debug.Log("베리의 과일 퀘스트 완료!");
        }
    }


    public void AcceptElQuest()
    {
        if (GameData.questStage == 3)
            GameData.questStage = 4;
    }


    public void CompleteElQuest()
    {
        if (GameData.questStage != 4)
            return;

        Inventory inventory = FindFirstObjectByType<Inventory>();

        if (inventory == null)
        {
            Debug.LogError("Inventory를 찾을 수 없습니다.");
            return;
        }

        if (inventory.RemoveFlower(3))
        {
            GameData.questStage = 5;
            Debug.Log("엘의 꽃 퀘스트 완료!");
        }
    }


    public void FinishFestival()
    {
        if (GameData.questStage != 5)
            return;

        GameData.questStage = 6;

        Debug.Log("마을 축제 퀘스트 완료!");

        if (onFestivalEnd != null)
            onFestivalEnd.Invoke();
    }
}
