using UnityEngine;
using TMPro;

public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;
    public int potions = 0;

    void Start()
    {
        keys = GameData.keys;
        if (keyText != null) keyText.text = "열쇠 " + keys;

        potions = GameData.potions;
    }

    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;
        if (keyText != null) keyText.text = "열쇠 " + keys;
    }

    public void AddPotion()
    {
        potions = GameData.potions + 1;
        GameData.potions = potions;

        // stateText(체력/공격력/물약 UI)를 즉시 새로고침
        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            stats.AddHp(0);
        }
    }
}