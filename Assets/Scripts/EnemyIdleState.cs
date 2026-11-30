using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdleState : TemplateState
{
    //protected StateMachineEnemyFSM _stateMachine;
    public EnemyIdleState(StateMachineEnemyFSM _stateMachine) : base(_stateMachine)
    {
    }
    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "EnemyIdleState");
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromState: " + "EnemyIdleState");
    }

    public override void UpdateLogic()
    {
        //Vector3 direction =
        Debug.Log("Idle");
        float distance = (_stateMachine.transform.position - _stateMachine.Player.position).magnitude;
        if (distance <= _stateMachine.Distance)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.move]);
        }
    }
}
