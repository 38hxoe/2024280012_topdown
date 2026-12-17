using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueBox : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;
    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;
    public Image portraitImage;

    [Header("이름 없을 때(나레이션) 위치 보정")]
    public GameObject namePanel;          // 이름 패널이 따로 있다면 연결 (없으면 비워둬도 됨)
    public float noNameY = 0f;            // 이름 없을 때 bodyText의 Y 위치 (보통 0)

    private Talk current;
    private int index = 0;
    private bool choosing = false;

    private Vector2 originalBodyPos;
    private TextAlignmentOptions originalAlignment;

    void Awake()
    {
        if (bodyText != null)
        {
            originalBodyPos = bodyText.rectTransform.anchoredPosition;
            originalAlignment = bodyText.alignment;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) { return; }
        Keyboard kb = Keyboard.current;
        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame) { Choose(1); }
            else if (kb.digit2Key.wasPressedThisFrame) { Choose(2); }
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen) { Next(); }
            else if (nearTalk != null) { Open(nearTalk); }
            else if (nearDoor != null) { nearDoor.Use(); }
        }
    }

    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;
        panel.SetActive(true);
        ShowLine();
    }

    void ShowLine()
    {
        string speaker = current.lines[index].speaker;
        bool hasName = !string.IsNullOrWhiteSpace(speaker);

        nameText.text = speaker;
        nameText.gameObject.SetActive(hasName);
        if (namePanel != null) namePanel.SetActive(hasName);

        bodyText.text = current.lines[index].text;

        if (hasName)
        {
            // 이름이 있을 때: 원래 위치 & 원래 정렬
            bodyText.alignment = originalAlignment;
            bodyText.rectTransform.anchoredPosition = originalBodyPos;
        }
        else
        {
            // 이름이 없을 때: 정중앙 정렬 + Y 중앙 위치
            bodyText.alignment = TextAlignmentOptions.Center;
            bodyText.rectTransform.anchoredPosition = new Vector2(originalBodyPos.x, noNameY);
        }

        Sprite face = current.lines[index].portrait;
        portraitImage.sprite = face;
        portraitImage.gameObject.SetActive(face != null);

        bool last = index == current.lines.Length - 1;
        if (last && current.choice1 != "") { ShowChoices(); }
    }

    void Next()
    {
        index += 1;
        if (index < current.lines.Length) { ShowLine(); }
        else { Close(); }
    }

    void ShowChoices()
    {
        choosing = true;
        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;
        choicePanel.SetActive(true);
    }

    void Choose(int number)
    {
        Talk chosen = current;
        Close();
        if (number == 1) { chosen.onChoice1.Invoke(); }
        else { chosen.onChoice2.Invoke(); }
    }

    void Close()
    {
        choosing = false;
        isOpen = false;
        panel.SetActive(false);
        choicePanel.SetActive(false);
    }
}