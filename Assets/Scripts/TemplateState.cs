using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemplateState
{
    protected StateMachineEnemyFSM _stateMachine;
    public TemplateState(StateMachineEnemyFSM stateMachine)
    {
        this._stateMachine = stateMachine;
    }

    public virtual void EnterToState() { }
    public virtual void UpdateLogic() { }
    public virtual void ExitFromState() { }
}
