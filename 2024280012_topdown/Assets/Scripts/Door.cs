using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public Talk lockedTalk;
    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            prompt.SetActive(true);
            dialogueBox.nearDoor = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            dialogueBox.nearDoor = null;
        }
    }

    public void Use()
    {
        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory.keys >= needKeys)
        {
            if (needKeys > 0)
            {
                inventory.keys -= needKeys;
                GameData.keys = inventory.keys;
                if (inventory.keyText != null)
                {
                    inventory.keyText.text = "열쇠 " + inventory.keys;
                }
                needKeys = 0; // 한 번 열린 문은 나갔다 다시 들어갈 때도 열려 있도록 잠금 해제
            }
            player.position = target.position;
        }
        else
        {
            lockedTalk.Say();
        }
    }
}