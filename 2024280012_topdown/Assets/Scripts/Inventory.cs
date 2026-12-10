using UnityEngine;
using TMPro;
public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public TMP_Text keyText;

    // 1. 여기에 Start() 함수 추가
    void Start()
    {
        keys = GameData.keys;
        keyText.text = "열쇠 " + keys;
    }

    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys; // 2. 여기에 이 한 줄만 추가
        keyText.text = "열쇠 " + keys;
    }
}
