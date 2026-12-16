using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float chaseRange = 7f;
    public Transform player;
    public DialogueBox dialogueBox;
    public LayerMask wallLayer; // 벽(Wall) 레이어 지정

    private Rigidbody2D rb;
    private Grid grid;

    public Sprite[] downSprites;
    public Sprite[] upSprites;
    public Sprite[] leftSprites;
    public Sprite[] rightSprites;
    private Sprite[] currentSprites;
    private float frameTimer = 0f;
    private int frameIndex = 0;
    public float frameTime = 0.15f;
    private SpriteRenderer sr;

    public string startDirection;

    // 길찾기용 변수
    private List<Vector2> currentPath = new List<Vector2>();
    private float pathUpdateTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        grid = FindFirstObjectByType<Grid>(); // 씬의 Grid 자동 인식

        switch (startDirection)
        {
            case "Left": currentSprites = leftSprites; break;
            case "Right": currentSprites = rightSprites; break;
            case "Up": currentSprites = upSprites; break;
            case "Down": currentSprites = downSprites; break;
            default: currentSprites = downSprites; break;
        }
    }

    void Update()
    {
        if (player == null) return;

        Vector2 toPlayer = player.position - transform.position;

        // 대화창이 열렸거나 인식 범위 밖이면 정지
        if ((dialogueBox != null && dialogueBox.isOpen) || toPlayer.magnitude > chaseRange)
        {
            rb.linearVelocity = Vector2.zero;
            currentPath.Clear();
        }
        else
        {
            // 0.25초마다 길(타일)을 다시 계산
            pathUpdateTimer -= Time.deltaTime;
            if (pathUpdateTimer <= 0f)
            {
                pathUpdateTimer = 0.25f;
                FindPath(transform.position, player.position);
            }

            // 계산된 길(웨이포인트)을 따라 이동
            if (currentPath.Count > 0)
            {
                Vector2 targetPos = currentPath[0];
                Vector2 moveDir = targetPos - (Vector2)transform.position;

                // 현재 칸 중심에 거의 도착했으면 다음 칸으로 목표 변경
                if (moveDir.magnitude < 0.15f)
                {
                    currentPath.RemoveAt(0);
                    if (currentPath.Count > 0)
                    {
                        targetPos = currentPath[0];
                        moveDir = targetPos - (Vector2)transform.position;
                    }
                }

                rb.linearVelocity = moveDir.normalized * moveSpeed;
            }
            else
            {
                // 바로 옆에 붙었거나 직선 시야가 트였을 때
                rb.linearVelocity = toPlayer.normalized * moveSpeed;
            }

            // 이동 방향에 따른 스프라이트 전환
            if (Mathf.Abs(rb.linearVelocity.y) > Mathf.Abs(rb.linearVelocity.x))
            {
                currentSprites = rb.linearVelocity.y > 0 ? upSprites : downSprites;
            }
            else if (rb.linearVelocity.sqrMagnitude > 0.01f)
            {
                currentSprites = rb.linearVelocity.x < 0 ? leftSprites : rightSprites;
            }
        }

        // 걷기 애니메이션 처리
        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            frameTimer -= Time.deltaTime;
            if (frameTimer <= 0f)
            {
                frameTimer = frameTime;
                frameIndex = (frameIndex + 1) % currentSprites.Length;
            }
        }
        else
        {
            frameIndex = 0;
        }

        if (currentSprites != null && currentSprites.Length > 0)
        {
            sr.sprite = currentSprites[frameIndex];
        }
    }

    // 타일 격자(Grid)를 읽어 벽을 피해가는 A* 길찾기
    void FindPath(Vector2 startWorld, Vector2 targetWorld)
    {
        currentPath.Clear();
        if (grid == null) return;

        Vector3Int startCell = grid.WorldToCell(startWorld);
        Vector3Int targetCell = grid.WorldToCell(targetWorld);

        if (startCell == targetCell) return;

        List<Vector3Int> openList = new List<Vector3Int> { startCell };
        HashSet<Vector3Int> closedSet = new HashSet<Vector3Int>();
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();
        Dictionary<Vector3Int, int> gScore = new Dictionary<Vector3Int, int> { [startCell] = 0 };
        Dictionary<Vector3Int, int> fScore = new Dictionary<Vector3Int, int> { [startCell] = Heuristic(startCell, targetCell) };

        Vector3Int[] dirs = { Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right };
        int safetyCount = 0;

        while (openList.Count > 0 && safetyCount < 300)
        {
            safetyCount++;
            Vector3Int current = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (fScore.GetValueOrDefault(openList[i], int.MaxValue) < fScore.GetValueOrDefault(current, int.MaxValue))
                {
                    current = openList[i];
                }
            }

            if (current == targetCell)
            {
                // 도착점부터 역추적하여 이동 경로 리스트 생성
                Vector3Int step = current;
                while (step != startCell)
                {
                    currentPath.Add(grid.GetCellCenterWorld(step));
                    step = cameFrom[step];
                }
                currentPath.Reverse();
                return;
            }

            openList.Remove(current);
            closedSet.Add(current);

            foreach (Vector3Int dir in dirs)
            {
                Vector3Int neighbor = current + dir;
                if (closedSet.Contains(neighbor)) continue;

                // 해당 타일 중심에 벽(Wall 레이어)이 있는지 확인 (목표 칸은 제외)
                Vector2 cellCenter = grid.GetCellCenterWorld(neighbor);
                if (neighbor != targetCell && Physics2D.OverlapBox(cellCenter, Vector2.one * 0.6f, 0f, wallLayer) != null)
                {
                    continue; // 벽이 있는 타일은 길에서 제외
                }

                int tentativeG = gScore[current] + 1;
                if (tentativeG < gScore.GetValueOrDefault(neighbor, int.MaxValue))
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(neighbor, targetCell);
                    if (!openList.Contains(neighbor))
                    {
                        openList.Add(neighbor);
                    }
                }
            }
        }
    }

    int Heuristic(Vector3Int a, Vector3Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}