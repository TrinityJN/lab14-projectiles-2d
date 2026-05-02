using UnityEngine;
using UnityEngine.InputSystem;

public class Player2DController : MonoBehaviour
{
    public float speed = 5.0f;
    public float jumpForce = 150;
    public bool isGrounded = false;

    private float moveValue;
    private Rigidbody2D _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null) // �Ѻ Input from keyboard �� D +1 (���), A -1 (����)
        {
            moveValue = (Keyboard.current.dKey.isPressed ? 1f : 0) - (Keyboard.current.aKey.isPressed ? 1f : 0);
        }

        _rb.velocity = new Vector2(moveValue * speed, _rb.velocity.y); // ��Ѻ�¡�������������ǵ����ȷҧ Input * Speed

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded) // ������ spacebar
        {
            _rb.AddForce(new Vector2(_rb.velocity.x, jumpForce)); // �����ç����͡� spacebar ���ⴴ
            Debug.Log("Jump!");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}