using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIdleState : BaseBossState
{
    public override void Enter(JellyfishBossContext ctx)
    {
        ctx.Animator.Play("Idle");
    }

    public override void Tick(JellyfishBossContext ctx, BossStateMachine fsm)
    {
        if (ctx.CanDetectPlayer())
        {
            fsm.ChangeState(new BossAttackState());
        }
    }
}