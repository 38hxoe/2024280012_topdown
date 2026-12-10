using UnityEngine;
public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init() { Reset(); }
    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;
        keys = 0;   // Reset 안, potions = 0; 아래에 추가


    }
     public static int keys = 0;   // potions 줄 아래에 추가
}
