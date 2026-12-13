
using UnityEngine;

public class DinoGame : MonoBehaviour
{
    public GameObject dino;
    public Rigidbody2D rb;

    public float salto = 7f;
    private float altura = 0;

    void Start()
    {
        rb = dino.GetComponent<Rigidbody2D>();

        altura = dino.transform.position.y;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (dino.transform.position.y <= altura + 0.05f &&
                Mathf.Abs(rb.linearVelocity.y) < 0.1f)
            {
                // Saltar
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x, salto);
            }
            else
            {
                if (dino.transform.position.y > altura + 0.05f)
                {
                    // Ya esta saltando
                }
            }
        }
    }
}
