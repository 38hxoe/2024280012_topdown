using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Battle : MonoBehaviour
{
    public string enemyName = "도적";
    public string startText = "도적이 길을 막았다!";
    public string winText = "도적을 쓰러뜨렸다!";
    public string lootText = "주머니 속에서 낡은 열쇠를 찾았다!";

    [Header("전투 시작 연출 (1번: 대화 후 전투 / 2번: ! 후 전투)")]
    public bool startWithTalk = false;    // [1번 모드] 체크 시 부딪혀도 바로 안 싸우고 Talk 대화 종료 후 Fight()로 시작
    public bool useAlertDelay = true;     // [2번 모드] 느낌표(!) 연출 사용
    public GameObject alertMark;          // 머리 위 '!' 말풍선 오브젝트
    public float alertDuration = 0.5f;    // Alert Range가 0일 때 접촉 후 멈추는 시간(초)
    public float alertRange = 0f;         // 0보다 크면 해당 거리에서 미리 '!'를 띄우고, 몸이 닿을 때 전투 시작
    public LayerMask wallLayer;           // 벽 너머 인식 방지 레이어

    [Header("주머니 조사 선택지 설정")]
    public bool hasLootChoice = true;
    public string pocketText = "고블린의 주머니가 무겁다.";
    public string refuseText = "왠지 신경이 쓰인다... 다시 확인해 볼까?";

    [Header("몬스터 이미지 설정")]
    public Sprite picture;
    public Sprite[] hurtPictures;
    public Sprite deadPicture;
    public float imageScale = 1f;         // ★ 추가: 기본 1배 (대장/보스만 1.5나 2 등으로 변경)

    public int hp = 5;
    public int attack = 2;
    public UnityEvent onWin;
    public BattleScreen screen;

    private float restTimer = 0f;
    private bool isAlerting = false;
    private Transform playerTransform;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        restTimer -= Time.deltaTime;

        // 발견 거리(alertRange)가 설정된 경우: 범위 안으로 들어오면 '!'만 띄워두고 전투는 닿을 때까지 대기
        if (!startWithTalk && useAlertDelay && alertRange > 0f && playerTransform != null && alertMark != null)
        {
            if (restTimer <= 0f && !screen.inBattle)
            {
                float dist = Vector2.Distance(transform.position, playerTransform.position);
                bool blockedByWall = Physics2D.Linecast(transform.position, playerTransform.position, wallLayer);

                if (dist <= alertRange && !blockedByWall)
                {
                    if (!alertMark.activeSelf) alertMark.SetActive(true);
                }
                else
                {
                    if (alertMark.activeSelf) alertMark.SetActive(false);
                }
            }
            else
            {
                if (alertMark.activeSelf) alertMark.SetActive(false);
            }
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        // 1번 모드(대화 후 전투)가 켜져 있으면 충돌 시 바로 전투를 시작하지 않음
        if (startWithTalk) return;

        bool isPlayer = collision.gameObject.CompareTag("Player");
        if (isPlayer && restTimer <= 0f && !screen.inBattle && !isAlerting)
        {
            // 이미 멀리서 '!'를 띄운 상태(alertRange > 0)라면 몸이 닿는 즉시 전투 돌입
            if (alertRange > 0f)
            {
                if (alertMark != null) alertMark.SetActive(false);
                screen.StartBattle(this);
            }
            else if (useAlertDelay)
            {
                StartCoroutine(AlertAndFight());
            }
            else
            {
                screen.StartBattle(this);
            }
        }
    }

    // [Alert Range가 0일 때] 접촉 후 0.5초 정지 -> 전투 돌입
    IEnumerator AlertAndFight()
    {
        isAlerting = true;
        Time.timeScale = 0f;

        if (alertMark != null)
        {
            alertMark.SetActive(true);
        }

        yield return new WaitForSecondsRealtime(alertDuration);

        if (alertMark != null)
        {
            alertMark.SetActive(false);
        }

        isAlerting = false;
        screen.StartBattle(this);
    }

    public void Fight() { screen.StartBattle(this); }
    public void Rest() { restTimer = 2f; }
}