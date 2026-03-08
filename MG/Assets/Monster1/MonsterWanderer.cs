using System.Collections;
using UnityEngine;

public class MonsterWanderer : MonoBehaviour
{
    [Header("이동 및 추격 설정")] // 인스펙터 표시를 "이동 및 추격 설정"으로 설정
    public float speed = 3f; // 오브젝트의 속도 = 3f
    public float chaseRange = 5f;    // 추격범위 = 5f;

    [Header("랜덤 방랑 설정")] // 인스펙터 표시를 "랜덤 방랑 설정"으로 설정
    public float stopChance = 0.5f;  // 걷다가 멈출 확률 0.5f. 숫자가 높을수록 멈출 확률 증가
    private bool isRandomWaiting = false; //isRandomWaiting을 거짓(off)으로 선언하겠다. 왜 거짓으로 선언하는지 모르겠음
    private int wanderDir = 1;       // 현재 방랑 방향 (1: 오른쪽, -1: 왼쪽)

    private Transform player; // 플레이어의 정보 선언, 플레이어를 추격하려면 플레이어의 정보가 필요하기 때문
    private Rigidbody2D rb; // 리지드바디2D 선언, 중력의 기능을 넣기 위함
    private Animator anim; // 애니메이터 기능 선언, 몬스터가 움직일 때 애니메이션을 넣기 위함

    private bool isChasing = false; // 추격을 하지 않는걸로 선언하겠다. 왜 안하는걸로 선언하는지 모르겠음
    private Vector2 moveDir; // 이건 뭔지 모르겠음

    void Start() // 맨 처음 실행되는 함수
    {
        rb = GetComponent<Rigidbody2D>(); // rb에 리지드바디 컴포넌트 기능을 제공함
        anim = GetComponent<Animator>(); // anim에 애니메이터 컴포넌트 기능을 제공함

        GameObject p = GameObject.FindGameObjectWithTag("Player"); // Player 태그가 붙은 옹브젝트를 찾아서 p에 저장함. GameObject는 자료형 타입임
        if (p != null) player = p.transform; // p가 null이 아니라면 player에 p의 위치, 회전, 크기 정보를 저장함. transform은 위치, 회전, 크기 정보를 저장하는 컴포넌트임

        // 시작하자마자 랜덤하게 방향 결정
        wanderDir = Random.value > 0.5f ? 1 : -1; // Random.value는 0과 1 사이의 랜덤한 값을 반환함. 조건 ? 참일 떄 값 : 거짓일 때 값.
        // Random.value가 0.5보다 큰게 참이면 1, 거짓이면 -1이 wanderDir에 저장됨. 1은 오른쪽, -1은 왼쪽을 의미함
    }

    void Update()
    {
        if (player == null) return; // 플레이어가 null이면 그냥 끝냄

        float distance = Vector2.Distance(transform.position, player.position); // 몬스터 위치와 플레이어 위치 사이의 거리를 계산해서 distance에 저장함

        // 1. 추격 로직 (한 번 발견하면 끝까지!)
        if (distance <= chaseRange || isChasing) // ||는 OR 이라는 뜻임. distance가 chaseRange보다 작거나 같음 or isChasing이라면
        {
            if (!isChasing) // 추적상태가 아니라면
            {
                StopAllCoroutines(); // 모든 코루틴 중단
                isRandomWaiting = false; // 랜덤 대기 상태 해제
                isChasing = true; // 추격 상태 활성화
            }

            
            moveDir = ((Vector2)player.position - (Vector2)transform.position).normalized; // 플레이어 위치에서 몬스터 위치를 빼서 방향을 구하고 정규화해서 moveDir에 저장함.
        }
        // 2. 방랑 로직 (추격 중이 아닐 때만)
        else
        {
            HandleWanderLogic(); //HandleWanderLogic 함수를 실행함. 이 함수는 추격 중이 아닐 때 방랑 할때 필요함.
        }

        FlipSprite(); // 스프라이트 뒤집기 함수 실행. 몬스터가 이동하는 방향에 따라 스프라이트를 뒤집어서 자연스럽게 보이도록 함.
        UpdateAnimation(); // 애니메이션 업데이트 함수 실행. 몬스터가 움직이는 상태에 따라 애니메이션을 변경하기 위해 필요함.
    }

    void HandleWanderLogic() // 방랑 로직 함수
    {
        if (isRandomWaiting) return; // 랜덤 대기 중이라면 그냥 끝냄

        // 확률적으로 멈춤 코루틴 실행
        if (Random.value < stopChance * Time.deltaTime) // Randomv.value가 stopChance * Time.deltaTime보다 작다면. stopChance는 멈출 확률. Time.deltaTime은 프레임 간의 시간 간격
        {
            StartCoroutine(RandomStopRoutine()); // 랜덤 멈춤 코루틴을 시작 코루틴에 저장하고 실행.
        }

        // 멈춰있는 게 아니라면 현재 wanderDir 방향으로 이동
        if (!isRandomWaiting) // 랜덤 대기 중이 아니라면
        {
            moveDir = new Vector2(wanderDir, 0); // x축으로 wanderDir 방향으로 이동하고, y축은 이동하지 않는 새로운 백터2를 moveDir에 저장
        }
    }

    IEnumerator RandomStopRoutine() // 랜덤 멈춤 코루틴 함수. IEnumerator는 코루틴을 만들 때 사용하는 자료형 타입임.
    {
        isRandomWaiting = true; // 랜덤 대기 상태 활성화
        moveDir = Vector2.zero; // moveDir을 0으로 해서 멈춤
        rb.velocity = new Vector2(0, rb.velocity.y); // x축 속도를 0, y축 속도는 유지하는 새로운 벡터2를 만들어 현재 속도에 적용함.

        yield return new WaitForSeconds(Random.Range(1f, 2.5f)); // Random.Range 1에서 2.5 사이의 랜덤한 값을 고름. WaitForSeconds는 랜덤으로 받은 값만큼 기다림.

        // 쉴 만큼 쉬었으면 방향을 랜덤하게 다시 정함
        wanderDir = Random.value > 0.3f ? 1 : -1; // 랜덤값이 0.3보다 크면, 1(오른쪽), 자긍면 -1(왼쪽)을 wanderDir에 저장함.
        isRandomWaiting = false; // 랜덤 대기 상태 해제
    }

    void FixedUpdate() // FixedUpdate는 물리 연산과 관련된 업데이트 함수임. 쓰는 이유: 컴퓨터 마다 사양이 다름 그래서 프레임이 일정하지 않을 수 있음 하지만 FixedUpdate는 일정한 시간 간격으로 실행되기 때문에 물리 연산이 필요한 경우에 사용함.
    {
        // 추격 중이거나 방랑 이동 중일 때만 속도 적용
        if (isChasing || !isRandomWaiting) // 추격 중이거나 랜덤 대기 중이 아니라면
        {
            rb.velocity = new Vector2(moveDir.x * speed, rb.velocity.y); // x축으로 속도와 moveDir을 곱한만큼의 속도, y축은 현재 속도를 유지하는 새로운Vector2를 만등러 현재 속도에 적용
        }
        else //추격 중이 아니고, 랜덤 대기 중이라면
        {
            rb.velocity = new Vector2(0, rb.velocity.y); // (x축으로 0만큼 속도와 y축으로 현재 속도)를 기반으로 새로운 Vector2를 만들어 현재 속도에 적용
        }
    }

    void FlipSprite() //뒤집기 스프라이트 함수
    {
        if (moveDir.x > 0) transform.localScale = new Vector3(-1, 1, 1); //moveDir의 x가 0보다 크면 오브젝트 크기를 (-1,1,1)로 설정함.
        else if (moveDir.x < 0) transform.localScale = new Vector3(1, 1, 1); //moveDir의 x가 0보다 작으면 오브젝트 크기를 (1,1,1)로 설정함.
    }

    void UpdateAnimation() // 애니메이션 업데이트 함수
    {
        if (anim == null) return; // 애니메이터가 null이면 그냥 끝냄
        bool isMoving = Mathf.Abs(rb.velocity.x) > 0.1f; // x축 속도의 절대값이 0.1보다 크면 isMoving은 참이라서 조건이 충족된다.
        anim.SetBool("isChasing", isMoving || isChasing);
        //isMoving이 참이거나 isChasing이 참이면 애니메이터에 isChasing 애니메이터를 활성화 하라.
    }
}
