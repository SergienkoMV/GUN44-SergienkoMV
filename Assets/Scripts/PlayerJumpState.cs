using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : TemplateState
{
    //protected StateMachineEnemyFSM _stateMachine;
    private bool _isJumped = false;
    private float _jumpHeigth = 2f;
    private float _jumpSpeed = 5f;
    private float _maxHeight;
    private float _currentPosition;
    private bool _moveUp;
    public bool IsJumped { get => _isJumped; }

    public PlayerJumpState(StateMachineEnemyFSM stateMachine) : base(stateMachine)
    {
    }

    public override void EnterToState()
    {
        Debug.Log("EnterToState: " + "PlayerJumpState");
        _isJumped = true;
        _currentPosition = _stateMachine.gameObject.transform.position.y;
        _maxHeight = _currentPosition + _jumpHeigth;
        _moveUp = true;
    }

    public override void ExitFromState()
    {
        Debug.Log("ExitFromState: " + "PlayerJumpState");
    }

    public override void UpdateLogic()
    {
        Debug.Log("Jump");
        Vector2 movement = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        if (_isJumped)
        {
            if (_stateMachine.gameObject.transform.position.y < _maxHeight && _moveUp)
            {
                _stateMachine.gameObject.transform.position += new Vector3(0, _jumpSpeed * Time.deltaTime);
                if(_stateMachine.gameObject.transform.position.y >= _maxHeight)
                {
                    _moveUp = false;
                }
            }
            else
            {
                _stateMachine.gameObject.transform.position -= new Vector3(0, _jumpSpeed * Time.deltaTime);
            }
        }
        if (_stateMachine.gameObject.transform.position.y <= _currentPosition)
        {
            _stateMachine.gameObject.transform.position = new Vector2(_stateMachine.gameObject.transform.position.x, _currentPosition);
            _isJumped = false;
            _stateMachine.ChangeState(_stateMachine.States[states.idle]);
        }
    }
}
