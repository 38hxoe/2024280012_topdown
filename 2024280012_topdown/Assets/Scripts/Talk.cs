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
    public UnityEvent onEnd; // 대화가 모두 끝났을 때 실행되는 이벤트

    [Header("특정 대사 시 캐릭터 이동 연출")]
    public Transform moveTarget;                   // 움직일 대상 (player 드래그)
    public string moveTriggerText = "!!!!";        // 이 글자가 대사에 나올 때 이동
    public Vector2 moveOffset = new Vector2(1f, 0f); // 이동할 거리 (오른쪽으로 1칸)
    public float moveDuration = 0.25f;             // 이동하는 데 걸리는 시간(초)

    public GameObject prompt;
    public DialogueBox dialogueBox;

    private bool wasTalking = false;
    private bool hasMoved = false;

    public void Say()
    {
        dialogueBox.nearTalk = this;
        dialogueBox.Open(this);
    }

    // 선택지 직후 창이 닫히는 타이밍을 피해 다음 대사를 바로 띄우는 함수
    public void SayNext(Talk nextTalk)
    {
        StartCoroutine(SayNextRoutine(nextTalk));
    }

    IEnumerator SayNextRoutine(Talk nextTalk)
    {
        yield return null; // 이전 선택지 창이 닫히는 프레임까지 대기
        if (nextTalk != null)
        {
            nextTalk.Say();
        }
    }

    void Update()
    {
        if (dialogueBox == null) return;

        // 1. 대화가 막 시작되었는지 감지
        if (!wasTalking && dialogueBox.isOpen && dialogueBox.nearTalk == this)
        {
            wasTalking = true;
            hasMoved = false;
        }

        // 2. 대화가 진행 중일 때 "!!!!" 대사가 뜨면 캐릭터 한 걸음 이동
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
        // 3. 대화가 완전히 닫혔을 때 종료 이벤트 실행
        else if (wasTalking && !dialogueBox.isOpen)
        {
            wasTalking = false;
            hasMoved = false;
            onEnd.Invoke();
        }
    }

    // TMP_Text와 일반 UI Text 둘 다 검사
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

    // Time.timeScale = 0(대화 일시정지) 상태에서도 부드럽게 이동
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
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            if (!wasTalking)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}