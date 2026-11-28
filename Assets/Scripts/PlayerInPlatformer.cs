using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInPlatformer : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private float _playerSpeed = 10f;
    [SerializeField] private float _jumpForce = 10f;
    [SerializeField] private bool _isGrounded = true;
    [SerializeField] private GameObject _flagClose;
    [SerializeField] private GameObject _flagOpen;
    private Rigidbody2D _player;
    private float _xAxis;
    private float _yAxis;
    private Vector2 move;
    private bool _gameOver = false;


    void Start()
    {
        _player = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!_gameOver)
        {
            _xAxis = Input.GetAxis("Horizontal") * _playerSpeed;
            if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
            {
                _yAxis = _jumpForce;
                _isGrounded = !_isGrounded;
                Debug.Log("Force jump is: " + _yAxis);
            }
            else
            {
                _yAxis = 0;
            }

            move = new Vector2(_xAxis, _yAxis);

            if (_xAxis != 0 || _yAxis != 0)
            {
                //Debug.Log(move);
                _player.AddForce(move);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Ground")
        {
            _isGrounded = true;
        }

        if (collision.collider.tag == "Enemy")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (collision.collider.tag == "Finish")
        {
            _flagClose.gameObject.SetActive(false);
            _flagOpen.gameObject.SetActive(true);
            _gameOver = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<TakebleObject>())
        {
            Destroy(collision.gameObject);
        }
    }
}
