using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovingState : TemplateState
{
    //protected StateMachineEnemyFSM _stateMachine;
    public EnemyMovingState(StateMachineEnemyFSM stateMachine) : base(stateMachine)
    {
    }

    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "EnemyMovingState");
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromState: " + "EnemyMovingState");
    }

    public override void UpdateLogic()
    {
        Debug.Log("Move");
        float distance = (_stateMachine.transform.position - _stateMachine.Player.position).magnitude;
        if (distance > _stateMachine.Distance)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.idle]);
        }

        else if (distance <= _stateMachine.AttackDistance)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.attack]);
        }
        else
        {
            Vector3 vec3 = (_stateMachine.Player.position - _stateMachine.transform.position).normalized * _stateMachine.movementSpeed * Time.deltaTime;
            _stateMachine.gameObject.transform.Translate(vec3);
        }
    }
}
