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

    // 영구적으로 최대 체력을 늘려주는 함수 (회복 물약 대 등)
    public void AddMaxHp(int amount)
    {
        GameData.maxHp += amount;
        GameData.hp += amount;

        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            stats.AddHp(0);
        }
    }

    // 영구적으로 공격력을 늘려주는 함수 (고블린 선물, 무기 강화 등)
    public void AddAttack(int amount)
    {
        GameData.attack += amount;

        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            stats.AddHp(0);
        }
    }

    // 마시면 체력을 깎는 함수 (독 물약, 상한 물약 등)
    public void DamagePotion(int amount)
    {
        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats != null)
        {
            stats.Damage(amount);
        }
    }
}