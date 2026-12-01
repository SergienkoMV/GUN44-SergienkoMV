using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : TemplateState
{
    //protected StateMachineEnemyFSM _stateMachine;
    public PlayerIdleState(StateMachineEnemyFSM _stateMachine) : base(_stateMachine)
    {
    }
    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "PlayerIdleState");
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromState: " + "PlayerIdleState");
    }

    public override void UpdateLogic()
    {
        Debug.Log("Idle");
        Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (Input.GetKeyDown(KeyCode.Space))
        {
                _stateMachine.ChangeState(_stateMachine.States[states.jump]);
        }
        else if (movement != Vector2.zero)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.move]);
        }
    }
}
