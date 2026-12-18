using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;
    public string choice1;
    public string choice2;
    public UnityEvent onChoice1;
    public UnityEvent onChoice2;
    public UnityEvent onEnd;

    [Header("자동 대화 설정 (항아리·함정 등)")]
    public bool autoTalk = false;

    [Header("특정 대사 시 캐릭터 이동 연출")]
    public Transform moveTarget;
    public string moveTriggerText = "!!!!";
    public Vector2 moveOffset = new Vector2(1f, 0f);
    public float moveDuration = 0.25f;

    public GameObject prompt;
    public DialogueBox dialogueBox;

    private bool wasTalking = false;
    private bool hasMoved = false;

    public void Say()
    {
        dialogueBox.nearTalk = this;
        dialogueBox.Open(this);
    }

    public void GivePotion(int amount)
    {
        GameData.potions += amount;
    }

    void Update()
    {
        if (dialogueBox == null) return;

        if (!wasTalking && dialogueBox.isOpen && dialogueBox.nearTalk == this)
        {
            wasTalking = true;
            hasMoved = false;
        }

        if (wasTalking && dialogueBox.isOpen)
        {
            if (!hasMoved && moveTarget != null && !string.IsNullOrEmpty(moveTriggerText))
            {
                if (CheckDialogueContains(moveTriggerText))
                {
                    hasMoved = true;
                    StartCoroutine(StepForward());
                }
            }
        }
        else if (wasTalking && !dialogueBox.isOpen)
        {
            wasTalking = false;
            hasMoved = false;
            onEnd.Invoke();
        }
    }

    bool CheckDialogueContains(string keyword)
    {
        TMP_Text[] tmpTexts = dialogueBox.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text t in tmpTexts)
        {
            if (t.text.Contains(keyword)) return true;
        }

        Text[] uiTexts = dialogueBox.GetComponentsInChildren<Text>(true);
        foreach (Text t in uiTexts)
        {
            if (t.text.Contains(keyword)) return true;
        }

        return false;
    }

    IEnumerator StepForward()
    {
        Vector3 startPos = moveTarget.position;
        Vector3 endPos = startPos + (Vector3)moveOffset;
        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            moveTarget.position = Vector3.Lerp(startPos, endPos, elapsed / moveDuration);
            yield return null;
        }

        moveTarget.position = endPos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogueBox.nearTalk = this;

            if (autoTalk)
            {
                if (prompt != null) prompt.SetActive(false);
                Say();
            }
            else
            {
                if (prompt != null) prompt.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (prompt != null) prompt.SetActive(false);
            if (!wasTalking)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}