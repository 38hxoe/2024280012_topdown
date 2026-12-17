using System.Collections;
using UnityEngine;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    public TMP_Text targetText;      // 타이핑 효과를 줄 텍스트
    public float typingSpeed = 0.08f; // 글자 하나당 걸리는 시간(초)
    public GameObject restartButton; // (선택) 타이핑 끝난 뒤 보여줄 '다시 시작' 버튼

    private string fullText;

    void Awake()
    {
        if (targetText == null)
        {
            targetText = GetComponent<TMP_Text>();
        }
        // 원래 적어둔 문구를 미리 기억해 둠
        if (targetText != null)
        {
            fullText = targetText.text;
        }
    }

    // 배드 엔딩 패널(Gameoverpanel_justice?)이 켜질 때마다 자동 실행
    void OnEnable()
    {
        if (targetText == null) return;

        // 빈칸 상태에서 시작
        targetText.text = "";

        // 다시 시작 버튼을 넣어뒀다면 타이핑 중엔 잠시 숨김
        if (restartButton != null)
        {
            restartButton.SetActive(false);
        }

        StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        foreach (char letter in fullText)
        {
            targetText.text += letter;
            // 게임이 멈춰 있어도(Time.timeScale = 0) 정상 작동하도록 Realtime 사용
            yield return new WaitForSecondsRealtime(typingSpeed);
        }

        // 타이핑이 끝나면 다시 시작 버튼 등장
        if (restartButton != null)
        {
            restartButton.SetActive(true);
        }
    }
}