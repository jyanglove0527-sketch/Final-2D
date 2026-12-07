using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private GameObject _kickLeft;
    [SerializeField] private GameObject _kickRight;
    [SerializeField] private GameController _gameController;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private float _speed;
    [SerializeField] private float _jump;

    private bool _facingLeft;
    private bool _isGrounded;

        private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        // Find the kick hitboxes (child objects named KickLeft / KickRight)
        if (_kickLeft == null) _kickLeft = transform.Find("KickLeft").gameObject;
        if (_kickRight == null) _kickRight = transform.Find("KickRight").gameObject;
    }
    
    // ------------------------------------------------------------------------
    private void Update()
    {
        // Move left/right
        float move = 0f;
        if (Input.GetKey(KeyCode.A))
        {
            move = -1f;
            _facingLeft = true;
        }
        if (Input.GetKey(KeyCode.D))
        {
            move = 1f;
            _facingLeft = false;
        }
        _rigidbody.linearVelocity = new Vector2(move * _speed, _rigidbody.linearVelocity.y);

        // Jump (only when on the ground)
        if (Input.GetKeyDown(KeyCode.W) && _isGrounded)
        {
            _rigidbody.AddForce(Vector2.up * _jump, ForceMode2D.Impulse);
            _isGrounded = false;
        }

        // Kick
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Kick();
        }

        // Facing and animation parameters
        _spriteRenderer.flipX = _facingLeft;
        _animator.SetBool("isWalking", move != 0f);
        _animator.SetBool("isJumping", !_isGrounded);
    }

    // ------------------------------------------------------------------------
    private void Kick()
    {
        _animator.SetTrigger("kick");

        if (_facingLeft)
        {
            _kickLeft.SetActive(true);
        }
        else
        {
            _kickRight.SetActive(true);
        }
    }

    // ------------------------------------------------------------------------
         private void OnCollisionStay2D(Collision2D collision)
    {
        // Only the Ground can make us grounded
        if (!collision.gameObject.CompareTag("Ground")) return;

        // Still flying up from a jump? Then we are not landed yet
        if (_rigidbody.linearVelocity.y > 0.1f) return;

        // Check every contact point: is any of them a floor under our feet?
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                _isGrounded = true;
            }
        }
    }

    // ------------------------------------------------------------------------
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Walking off a ledge means we are in the air
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = false;
        }
    }
}