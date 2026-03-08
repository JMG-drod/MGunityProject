using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    Rigidbody2D rb;
    public GameObject groundcheck;
    public LayerMask groundLayer;
    Animator anim;
    SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // 1. 이동 및 방향 전환
        float LR = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(LR * speed, rb.velocity.y);

        if (LR < 0) transform.localScale = new Vector3(-1, 1, 1);
        else if (LR > 0) transform.localScale = new Vector3(1, 1, 1);

        // 2. 점프 (바닥 체크 포함)
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // 3. 가변 점프 (버튼 떼면 하강 속도 조절)
        if (Input.GetKeyUp(KeyCode.Space) && rb.velocity.y > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }

        // 4. 애니메이션 파라미터 업데이트
        anim.SetFloat("speed", Mathf.Abs(LR)); // rb.velocity.x 보다 LR이 더 정확합니다.
        anim.SetBool("IsGrounded", IsGrounded());
    }

    // 정확한 바닥 체크 (박스 방식 하나로 통합)
    bool IsGrounded()
    {
        // OverlapBox를 사용하여 양 끝단에 걸쳐 있어도 점프가 가능하게 합니다.
        return Physics2D.OverlapBox(groundcheck.transform.position, new Vector2(0.5f, 0.1f), 0, groundLayer);
    }

    // 에디터 씬 뷰에서 바닥 체크 범위를 빨간 박스로 보여줍니다.
    void OnDrawGizmos()
    {
        if (groundcheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(groundcheck.transform.position, new Vector2(0.5f, 0.1f));
        }
    }
}