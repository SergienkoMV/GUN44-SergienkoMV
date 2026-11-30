using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : TemplateState
{
    public EnemyAttackState(StateMachineEnemyFSM stateMachine) : base(stateMachine)
    {
    }

    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "EnemyAttackState");
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromStat: " + "EnemyAttackState");
    }

    public override void UpdateLogic()
    {
        Debug.Log("Attack");

       float distance = (_stateMachine.transform.position - _stateMachine.Player.position).magnitude;
        if (distance > _stateMachine.AttackDistance)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.idle]);
        }

    }
}
