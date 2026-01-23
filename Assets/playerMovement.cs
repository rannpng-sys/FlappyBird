using UnityEngine;
using UnityEngine.UI;

public class playerMovement : MonoBehaviour
{
    Rigidbody2D Rb;
    public float jumpForce;

    public Text scoreText;   // TEXT UI
    int score = 0;           // SCORE

    void Start()
    {
        Rb = GetComponent<Rigidbody2D>();
        scoreText.text = score.ToString(); // tampilkan 0
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Rb.velocity = Vector2.up * jumpForce;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("point"))
        {
            score++;
            scoreText.text = score.ToString();
        }
    }
}
