using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FlyBehaviorScript : MonoBehaviour
{
    public float strength = 5f;
    public float maxUpVelocity = 7f;   // prevents crazy stacking

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Keyboard + Mouse
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Boost();
        }

        // Touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                Boost();
            }
        }
    }

    private void Boost()
    {
        rb.velocity += Vector2.up * strength;

        // Clamp upward velocity for weight + control
        if (rb.velocity.y > maxUpVelocity)
            rb.velocity = new Vector2(rb.velocity.x, maxUpVelocity);
    }

      private void OnCollisionEnter2D(Collision2D collision)
    { 
        // Call GameOver from the singleton instance
        GameOverHandler.Instance.GameOver();
    }
}


