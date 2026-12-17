using UnityEngine;

public class TrapPotion : MonoBehaviour
{
    public int damage = 1;           // 깎일 체력 수치
    public Talk firstWarningTalk;    // 처음 먹었을 때 띄울 경고 대사 (DialogueBox 연결 필수)

    // 어떤 회색 병이든 '제일 처음' 먹었을 때만 대사가 1번 뜨도록 기억하는 변수
    private static bool hasWarned = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // 1. 데미지 적용
        Inventory inv = other.GetComponent<Inventory>();
        if (inv != null)
        {
            inv.DamagePotion(damage);
        }
        else
        {
            PlayerStats stats = FindFirstObjectByType<PlayerStats>();
            if (stats != null) stats.Damage(damage);
        }

        // 2. 아직 경고 대사를 본 적이 없으면 1회 실행
        if (!hasWarned && firstWarningTalk != null)
        {
            hasWarned = true;
            firstWarningTalk.Say();
        }

        // 3. 먹은 물약 사라지게 하기
        gameObject.SetActive(false);
    }

    // 게임을 다시 시작하거나 씬을 재도전할 때 경고 기록을 초기화하고 싶다면 호출
    public static void ResetWarning()
    {
        hasWarned = false;
    }
}