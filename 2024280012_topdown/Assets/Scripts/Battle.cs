using UnityEngine;
using UnityEngine.Events;

public class Battle : MonoBehaviour
{
    public string enemyName = "도적";
    public string startText = "도적이 길을 막았다!";
    public string winText = "도적을 쓰러뜨렸다!";
    public string lootText = "주머니 속에서 낡은 열쇠를 찾았다!";

    [Header("주머니 조사 선택지 설정")]
    public bool hasLootChoice = true;
    public string pocketText = "고블린의 주머니가 무겁다.";
    public string refuseText = "왠지 신경이 쓰인다... 다시 확인해 볼까?";

    [Header("전투 시작 방식")]
    public bool startWithTalk = false;

    [Header("몬스터 이미지 설정")]
    public Sprite picture;          // 0단계: 멀쩡한 기본 모습
    public Sprite[] hurtPictures;   // 1~3단계: 맞을 때마다 순서대로 유지될 상처 스프라이트
    public Sprite deadPicture;      // 마지막: KO 표정 스프라이트
    public float imageScale = 1f;   // 몬스터별 이미지 배율
    public Vector2 imageOffset = Vector2.zero; // X: 좌우, Y: 상하 이동 (보스만 위로 올릴 때 Y를 양수로)

    [Header("보스전 전용: 위기 시 고블린 난입 이벤트")]
    public bool hasGoblinHelp = false;
    public int helpTriggerHp = 15;
    public int helpDamage = 60;
    public int helpHeal = 15;
    public string helpIntroText = "이대로는 위험해...!";
    public string helpArriveText = "그때, 풀려난 고블린들이 보스방으로 뛰어 들어왔다!";
    public string helpAttackText = "협공! 대장에게 큰 피해를 입혔다!";

    public int hp = 5;
    public int attack = 2;
    public UnityEvent onWin;
    public BattleScreen screen;
    private float restTimer = 0f;

    void Update()
    {
        restTimer -= Time.deltaTime;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (startWithTalk) return;

        bool isPlayer = collision.gameObject.CompareTag("Player");
        if (isPlayer && restTimer <= 0f && !screen.inBattle)
        {
            screen.StartBattle(this);
        }
    }

    public void Fight() { screen.StartBattle(this); }
    public void Rest() { restTimer = 2f; }
}
```[cite: 10]

### 저장 후 확인
* 콘솔의 `imageOffset` 에러가 사라지고, 보스 오브젝트의 **`Battle (Script)`**에 **`Image Offset`** 칸이 생깁니다.
* **`Image Offset`의 `Y`** 값을 `40 ~ 80` 정도로 올려보시면 보스만 위로 올라갑니다.
* 덮어쓴 뒤 보스 오브젝트에 입력해 두셨던 **`Help Trigger Hp`, `Help Damage`, `On Win ()`** 등의 값이 초기화되지 않았는지 한 번만 확인해 주세요.