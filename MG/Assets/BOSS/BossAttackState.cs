using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackState : BaseBossState
{
    public override void Enter(JellyfishBossContext ctx)
    {
        ctx.Animator.Play("Attack");
    }

    public override void Tick(JellyfishBossContext ctx, BossStateMachine fsm)
    {
        if (!ctx.CanDetectPlayer())
        {
            fsm.ChangeState(new BossIdleState());
            return;
        }

        if (!ctx.IsPlayerInAttackRange())
        {
            // 사거리 밖이면 추격 상태로 바꾸거나 대기합니다.
            return;
        }

        if (ctx.CanAttack())
        {
            // 여기서 직접 데미지를 주는 대신 총알을 발사합니다!
            DoElectricAttack(ctx);
            ctx.ResetAttackCooldown();
        }
    }

    private void DoElectricAttack(JellyfishBossContext ctx)
    {
        // 1. 안전장치: 프리팹이나 플레이어가 없으면 실행 안 함
        if (ctx.BulletPrefab == null || ctx.Player == null) return;

        // 2. 총알 생성 (위치: 발사지점, 회전: 기본값)
        GameObject bulletGo = Object.Instantiate(ctx.BulletPrefab, ctx.FirePoint.position, Quaternion.identity);

        // 3. 총알 스크립트 가져오기
        JellyfishBullet bullet = bulletGo.GetComponent<JellyfishBullet>();

        if (bullet != null)
        {
            // 4. 발사 방향 계산 (플레이어 위치 - 내 위치)
            Vector2 direction = ctx.Player.position - ctx.FirePoint.position;

            // 5. 총알에게 데이터 전달 (방향, 속도, 데미지)
            bullet.Setup(direction, ctx.BulletSpeed, ctx.AttackDamage);
        }
    }

    public override void Exit(JellyfishBossContext ctx) { }
}