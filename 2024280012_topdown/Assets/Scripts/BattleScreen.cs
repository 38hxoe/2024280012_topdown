using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class BattleScreen : MonoBehaviour
{
    public GameObject panel;
    public Image enemyImage;
    public TMP_Text enemyText;
    public TMP_Text messageText;
    public TMP_Text[] menuTexts;
    public BattleAction[] actions;
    public PlayerStats playerStats;
    public int potionHeal = 5;
    public bool inBattle = false;

    [Header("기존 전투 UI 창 (승리 시 숨길 오브젝트)")]
    public GameObject battleMessagePanel;
    public GameObject battleMenuPanel;

    [Header("승리 & 주머니 선택지 전용 패널")]
    public GameObject winDialoguePanel;
    public TMP_Text winMessageText;
    public GameObject lootChoicePanel;
    public TMP_Text[] lootChoiceTexts;

    [Header("피격 연출 설정")]
    public Color hitColor = new Color(1f, 0.35f, 0.35f);
    public float shakeAmount = 15f;

    private Battle enemy;
    private int enemyHp;
    private int hitCount = 0;
    private int cursor = 0, startFrame = 0;
    private bool isEnding = false;
    private Vector2 originalImagePos;
    private Vector3 originalImageScale; // ★ 추가: 기본 이미지 크기 기억

    void Awake()
    {
        if (enemyImage != null)
        {
            originalImagePos = enemyImage.rectTransform.anchoredPosition;
            originalImageScale = enemyImage.rectTransform.localScale; // ★ 추가
        }
    }

    public void StartBattle(Battle target)
    {
        enemy = target;
        enemyHp = enemy.hp;
        hitCount = 0;
        enemyImage.sprite = enemy.picture;
        enemyImage.color = Color.white;
        enemyImage.rectTransform.anchoredPosition = originalImagePos;
        enemyImage.rectTransform.localScale = originalImageScale * enemy.imageScale; // ★ 추가: 몬스터별 배율 적용
        enemyImage.gameObject.SetActive(true);

        if (battleMessagePanel != null) battleMessagePanel.SetActive(true);
        if (battleMenuPanel != null) battleMenuPanel.SetActive(true);
        if (winDialoguePanel != null) winDialoguePanel.SetActive(false);
        if (lootChoicePanel != null) lootChoicePanel.SetActive(false);

        cursor = 0;
        startFrame = Time.frameCount;
        inBattle = true;
        isEnding = false;
        Time.timeScale = 0f;
        panel.SetActive(true);
        messageText.text = enemy.startText;
    }

    void LateUpdate()
    {
        if (inBattle && !isEnding && Time.frameCount > startFrame)
        {
            Keyboard kb = Keyboard.current;
            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;
            if (up && cursor > 0) { cursor -= 1; }
            if (down && cursor < actions.Length - 1) { cursor += 1; }
            Draw();
            if (kb.eKey.wasPressedThisFrame)
            {
                actions[cursor].onSelect.Invoke();
            }
        }
    }

    void Draw()
    {
        enemyText.text = enemy.enemyName + "  체력 " + enemyHp;
        for (int i = 0; i < menuTexts.Length; i++)
        {
            string mark = "    ";
            if (i == cursor) { mark = "▶ "; }
            if (i < actions.Length)
            {
                menuTexts[i].text = mark + actions[i].text;
            }
            else { menuTexts[i].text = ""; }
        }
    }

    public void Attack()
    {
        enemyHp -= GameData.attack;
        hitCount += 1;

        if (enemyHp <= 0)
        {
            enemyHp = 0;
            Draw();
            StartCoroutine(WinSequence());
        }
        else
        {
            StartCoroutine(HitEffect());
            string a = enemy.enemyName + "에게 " + GameData.attack;
            EnemyTurn(a + " 피해!");
        }
    }

    IEnumerator HitEffect()
    {
        RectTransform rt = enemyImage.rectTransform;
        enemyImage.color = hitColor;

        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float offsetX = Mathf.Sin(elapsed * 60f) * shakeAmount;
            rt.anchoredPosition = originalImagePos + new Vector2(offsetX, 0f);
            yield return null;
        }

        enemyImage.color = Color.white;
        rt.anchoredPosition = originalImagePos;

        if (enemy.hurtPictures != null && enemy.hurtPictures.Length > 0)
        {
            int stageIndex = Mathf.Clamp(hitCount - 1, 0, enemy.hurtPictures.Length - 1);
            if (enemy.hurtPictures[stageIndex] != null)
            {
                enemyImage.sprite = enemy.hurtPictures[stageIndex];
            }
        }
    }

    IEnumerator WinSequence()
    {
        isEnding = true;
        Battle currentEnemy = enemy; // 현재 전투 대상 고정

        // 1. 마지막 일격 빨간 번쩍임 + 흔들림
        yield return StartCoroutine(HitEffect());

        // 2. KO 스프라이트 교체
        if (currentEnemy.deadPicture != null)
        {
            enemyImage.sprite = currentEnemy.deadPicture;
        }
        enemyImage.color = Color.white;

        // 3. 기존 전투 창 숨기고 긴 승리 대사 패널 켜기
        if (battleMessagePanel != null) battleMessagePanel.SetActive(false);
        if (battleMenuPanel != null) battleMenuPanel.SetActive(false);
        if (winDialoguePanel != null) winDialoguePanel.SetActive(true);

        TMP_Text activeText = (winMessageText != null) ? winMessageText : messageText;

        // 4. 1단계 처치 대사
        string firstLine = string.IsNullOrEmpty(currentEnemy.winText)
            ? currentEnemy.enemyName + "을(를) 쓰러뜨렸다!"
            : currentEnemy.winText;
        activeText.text = firstLine + " ▼";

        yield return null;
        yield return new WaitUntil(() => Keyboard.current.eKey.wasPressedThisFrame);

        // 5. 보상(주머니 조사) 단계
        if (!string.IsNullOrEmpty(currentEnemy.lootText))
        {
            if (currentEnemy.hasLootChoice)
            {
                while (true)
                {
                    activeText.text = currentEnemy.pocketText;
                    if (lootChoicePanel != null) lootChoicePanel.SetActive(true);

                    int choice = 0;
                    yield return null;

                    while (true)
                    {
                        Keyboard kb = Keyboard.current;
                        if (kb.upArrowKey.wasPressedThisFrame) { choice = 0; }
                        if (kb.downArrowKey.wasPressedThisFrame) { choice = 1; }

                        if (lootChoiceTexts != null && lootChoiceTexts.Length >= 2)
                        {
                            lootChoiceTexts[0].text = (choice == 0 ? "▶ " : "    ") + "뒤져본다";
                            lootChoiceTexts[1].text = (choice == 1 ? "▶ " : "    ") + "내려놓는다";
                        }

                        if (kb.eKey.wasPressedThisFrame) { break; }
                        yield return null;
                    }

                    if (lootChoicePanel != null) lootChoicePanel.SetActive(false);

                    if (choice == 0)
                    {
                        activeText.text = currentEnemy.lootText + " ▼";

                        yield return null;
                        yield return new WaitUntil(() => Keyboard.current.eKey.wasPressedThisFrame);
                        break;
                    }
                    else
                    {
                        activeText.text = currentEnemy.refuseText + " ▼";
                        yield return null;
                        yield return new WaitUntil(() => Keyboard.current.eKey.wasPressedThisFrame);
                    }
                }
            }
            else
            {
                activeText.text = currentEnemy.lootText + " ▼";

                yield return null;
                yield return new WaitUntil(() => Keyboard.current.eKey.wasPressedThisFrame);
            }
        }

        // 6. 1번째 전투 완전 종료 및 1번째 고블린 제거
        if (winDialoguePanel != null) winDialoguePanel.SetActive(false);
        if (lootChoicePanel != null) lootChoicePanel.SetActive(false);
        enemyImage.gameObject.SetActive(true);
        End();
        Destroy(currentEnemy.gameObject);

        // 7. 모든 창이 정리된 뒤 열쇠 지급 및 2번째 고블린 전투(onWin) 실행
        currentEnemy.onWin.Invoke();
    }

    public void UsePotion()
    {
        if (GameData.potions > 0)
        {
            GameData.potions -= 1;
            playerStats.AddHp(potionHeal);
            EnemyTurn("물약으로 체력 회복!");
        }
        else { messageText.text = "물약이 없다."; }
    }

    void EnemyTurn(string message)
    {
        messageText.text = message + " 반격 -" + enemy.attack;
        if (GameData.hp <= enemy.attack) { End(); }
        playerStats.Damage(enemy.attack);
    }

    public void Run()
    {
        End();
        enemy.Rest();
    }

    void End()
    {
        inBattle = false;
        isEnding = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }
}