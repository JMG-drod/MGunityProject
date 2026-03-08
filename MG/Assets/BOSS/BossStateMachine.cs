using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStateMachine : MonoBehaviour
{
    [SerializeField] private JellyfishBossContext context;
    private BaseBossState currentState;

    private void Start()
    {
        ChangeState(new BossIdleState());
    }

    private void Update()
    {
        context.TickCommon(Time.deltaTime);
        currentState?.Tick(context, this);
    }

    public void ChangeState(BaseBossState next)
    {
        currentState?.Exit(context);
        currentState = next;
        currentState.Enter(context);
    }
}
