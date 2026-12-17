using UnityEngine;

public class Door : MonoBehaviour
{
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public Talk lockedTalk;

    [Header("열쇠 사용 확인 선택지 (비워두면 바로 열림)")]
    public Talk confirmTalk;

    [Header("철창 이미지 교체 설정 (던전 문용)")]
    public bool swapGate = false;    // 체크 시 이동 대신 닫힌 문 ↔ 열린 문 교체
    public GameObject closedGate;    // 1번: 닫힌 철창 오브젝트 (충돌체 포함)
    public GameObject openGate;      // 2번: 열린 철창 오브젝트

    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            if (prompt != null) prompt.SetActive(true);
            dialogueBox.nearDoor = this;
            dialogueBox.nearTalk = null; // 이전에 뜬 잠금 대사가 E키를 가로채지 않게 초기화
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null) prompt.SetActive(false);
            dialogueBox.nearDoor = null;
            if (dialogueBox.nearTalk == lockedTalk || dialogueBox.nearTalk == confirmTalk)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }

    public void Use()
    {
        Inventory inventory = player.GetComponent<Inventory>();

        if (inventory.keys >= needKeys)
        {
            // 열쇠가 필요하고, 확인 질문(confirmTalk)이 연결되어 있으면 선택지 창 띄우기
            if (needKeys > 0 && confirmTalk != null)
            {
                confirmTalk.Say();
            }
            else
            {
                OpenDoor();
            }
        }
        else if (lockedTalk != null)
        {
            lockedTalk.Say();
        }
    }

    // 선택지 "사용한다" (On Choice 1)에서 호출할 함수
    public void OpenDoor()
    {
        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory.keys < needKeys) return;

        if (needKeys > 0)
        {
            inventory.keys -= needKeys;
            GameData.keys = inventory.keys;
            if (inventory.keyText != null)
            {
                inventory.keyText.text = "열쇠 " + inventory.keys;
            }
            needKeys = 0;
        }

        if (swapGate)
        {
            if (prompt != null) prompt.SetActive(false);
            dialogueBox.nearDoor = null;
            if (dialogueBox.nearTalk == lockedTalk || dialogueBox.nearTalk == confirmTalk)
            {
                dialogueBox.nearTalk = null;
            }

            if (closedGate != null) closedGate.SetActive(false);
            if (openGate != null) openGate.SetActive(true);

            Collider2D triggerCol = GetComponent<Collider2D>();
            if (triggerCol != null) triggerCol.enabled = false;
        }
        else if (target != null)
        {
            player.position = target.position;
        }
    }
}