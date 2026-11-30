using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.VersionControl.Asset;

public class StateMachineEnemyFSM : MonoBehaviour
{
    public TemplateState CurrenState { get; private set; }
    public Dictionary<states, TemplateState> States;
    public Transform Player;
    public float Distance = 10f;
    public float AttackDistance = 1f;
    public float movementSpeed = 1f;

    void Start()
    {
        //States.Add(states.idle, new StateIdle(StateMachineEnemyFSM));
        //States.Add(states.move, new StateMove(StateMachineEnemyFSM));
        //Dictionary<states, TemplateState> States;
        CurrenState = GetInitialState();
        if (CurrenState != null)
        {
            CurrenState.EnterToState();
        }
    }

    void Update()
    {
        if (CurrenState != null)
        {
            CurrenState.UpdateLogic();
        }
    }

    public void ChangeState(TemplateState newState)
    {
        CurrenState.ExitFromState();
        CurrenState = newState;
        CurrenState.EnterToState();
    }

    protected virtual TemplateState GetInitialState()
    {
        return null;
    }
}
