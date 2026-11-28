using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInTopDown : MonoBehaviour
{
    [SerializeField] private float _playerSpeed = 1f;
    private Rigidbody2D _player;
    private float _xAxis;
    private float _yAxis;
    // Start is called before the first frame update
    void Start()
    {
        _player = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        _xAxis = Input.GetAxis("Horizontal");
        _yAxis = Input.GetAxis("Vertical");

        if (_xAxis != 0 || _yAxis != 0)
        {
            //var move = new Vector3(_xAxis, _yAxis, 0) * _playerSpeed;
            //transform.position += move;
            var move = new Vector2(_xAxis, _yAxis) * _playerSpeed;
            _player.AddForce(move);
        }
        
        
    }
}
