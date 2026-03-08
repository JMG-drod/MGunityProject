using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDieState : BaseBossState
{
    public override void Enter(JellyfishBossContext ctx)
    {
        // 1. 죽는 애니메이션 재생
        ctx.Animator.Play("Die");

        // 2. 보스의 공통 로직(이동, 공격 쿨다운 등) 중지
        ctx.enabled = false;

        // 3. 물리 충돌 비활성화 (시체에 총알이 더 부딪히지 않게)
        Collider2D col = ctx.GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 4. 오브젝트 삭제 (2초 뒤에 사라짐)
        // 애니메이션 길이에 맞춰 숫자를 조절하세요.
        Object.Destroy(ctx.gameObject, 2f);
    }
}