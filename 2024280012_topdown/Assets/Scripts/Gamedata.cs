using UnityEngine;

public static class GameData
{
    public static int maxHp = 20;
    public static int hp = 20;
    public static int attack = 2;
    public static int potions = 0;
    public static int keys = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init() { Reset(); }

    public static void Reset()
    {
        maxHp = 20;
        hp = 20;
        attack = 2;
        potions = 0;
        keys = 0;
    }
}