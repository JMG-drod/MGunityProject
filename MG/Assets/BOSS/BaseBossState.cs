using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseBossState
{
    public virtual void Enter(JellyfishBossContext ctx) { }
    public virtual void Tick(JellyfishBossContext ctx, BossStateMachine fsm) { }
    public virtual void Exit(JellyfishBossContext ctx) { }
}