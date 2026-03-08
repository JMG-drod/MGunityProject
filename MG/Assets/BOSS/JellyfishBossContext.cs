using UnityEngine;

/// <summary>
/// [설치] 해파리 보스 루트 오브젝트
/// [역할] 보스 FSM 상태들이 공유하는 모든 데이터 제공 및 공통 로직 처리
/// </summary>

public class JellyfishBossContext : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visualChild;

    [Header("Hover")]
    [SerializeField] private float hoverAmplitude = 0.3f;
    [SerializeField] private float hoverSpeed = 1.2f;

    [Header("Combat")]
    [SerializeField] private float detectRange = 10f;
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float attackCooldownSec = 2f;
    [SerializeField] private int attackDamage = 10;

    // --- 추가 및 변형된 부분: 원거리 공격용 데이터 ---
    [SerializeField] private GameObject bulletPrefab; // 발사할 총알 프리팹
    [SerializeField] private Transform firePoint;     // 총알이 나가는 위치 (입 부분)
    [SerializeField] private float bulletSpeed = 5f;   // 총알 날아가는 속도

    public GameObject BulletPrefab => bulletPrefab;
    public Transform FirePoint => firePoint;
    public float BulletSpeed => bulletSpeed;
    public int AttackDamage => attackDamage;
    // ----------------------------------------------

    private float attackCooldown = 0f;
    private float hoverTimer = 0f;

    [Header("Health")]
    [SerializeField] private int maxHP = 100;
    private int currentHP;
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;

    private void Awake()
    {
        currentHP = maxHP;
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (visualChild == null && transform.childCount > 0)
        {
            visualChild = transform.GetChild(0);
        }
        
        // firePoint를 따로 설정 안 했다면 보스 위치로 설정
        if (firePoint == null) firePoint = transform;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        Debug.Log($"Jellyfish HP: {currentHP}/{maxHP}");

        if (currentHP <= 0)
        {
            GetComponent<BossStateMachine>().ChangeState(new BossDieState());
        }
    }

    public void TickCommon(float dt)
    {
        UpdateCooldown(dt);
        UpdateHover(dt);
    }

    private void UpdateCooldown(float dt)
    {
        if (attackCooldown > 0f)
        {
            attackCooldown -= dt;
            if (attackCooldown < 0f) attackCooldown = 0f;
        }
    }

    private void UpdateHover(float dt)
    {
        if (visualChild == null) return;
        hoverTimer += dt * hoverSpeed;
        float yOffset = Mathf.Sin(hoverTimer) * hoverAmplitude;
        visualChild.localPosition = new Vector3(0, yOffset, 0);
    }

    // ===== Getter (변형 없음) =====
    public Transform Player => player;
    public Animator Animator => animator;
    public float DetectRange => detectRange;
    public float AttackRange => attackRange;

    public bool CanDetectPlayer()
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= detectRange;
    }

    public bool IsPlayerInAttackRange()
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= attackRange;
    }

    public bool CanAttack() => attackCooldown <= 0f;

    public void ResetAttackCooldown() => attackCooldown = attackCooldownSec;
}