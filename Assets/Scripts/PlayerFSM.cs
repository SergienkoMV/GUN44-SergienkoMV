using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFSM : StateMachineEnemyFSM
{

    void Awake()
    {
        States = new Dictionary<states, TemplateState>();
        States.Add(states.idle, new PlayerIdleState(this));
        States.Add(states.move, new PlayerMovingState(this));
        States.Add(states.attack, new PlayerAttackState(this));
        States.Add(states.jump, new PlayerJumpState(this));
    }

    public Vector2 Movement()
    {
        return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }

    protected override TemplateState GetInitialState()
    {
        return States[states.idle];
    }
}
