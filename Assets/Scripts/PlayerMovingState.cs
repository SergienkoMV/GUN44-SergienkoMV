using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovingState : TemplateState
{
    //protected StateMachineEnemyFSM _stateMachine;
    public PlayerMovingState(StateMachineEnemyFSM stateMachine) : base(stateMachine)
    {
    }

    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "PlayerMovingState");
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromState: " + "PlayerMovingState");
    }

    public override void UpdateLogic()
    {
        Debug.Log("Move");
        Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (movement == Vector2.zero)
        {
            _stateMachine.ChangeState(_stateMachine.States[states.idle]);
        }
        else if(Input.GetKeyDown(KeyCode.Space))
        {
            _stateMachine.ChangeState(_stateMachine.States[states.jump]);
        }
        else
        {
            _stateMachine.gameObject.transform.Translate(movement.normalized * _stateMachine.movementSpeed * Time.deltaTime);
        }
    }
}
