using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFSM : StateMachineEnemyFSM
{

    public EnemyIdleState EnemyIdleState;

    void Awake()
    {
        States = new Dictionary<states, TemplateState>();
        States.Add(states.idle, new EnemyIdleState(this));
        States.Add(states.move, new EnemyMovingState(this));
        States.Add(states.attack, new EnemyAttackState(this));
    }

    protected override TemplateState GetInitialState()
    {
        return States[states.idle];
    }
}
