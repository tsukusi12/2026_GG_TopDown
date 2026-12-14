
using UnityEngine;

public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;

    public static int fruits = 0;
    public static int flowers = 0;

    public static bool forestGateOpened = false;
    public static bool farmGateOpened = false;


    public static int questStage = 0;

   
    public static string currentQuestText = "촌장님을 만나러 가자.";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        Reset();
    }

    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;

        fruits = 0;
        flowers = 0;

        forestGateOpened = false;
        farmGateOpened = false;

        questStage = 0;

        currentQuestText = "촌장님을 만나러 가자.";
    }
}
