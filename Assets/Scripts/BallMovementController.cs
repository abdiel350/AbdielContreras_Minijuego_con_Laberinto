using UnityEngine;

public class BallMovementController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveForce = 20f;
    public float maxSpeed = 6f;

    [Header("Pegado al suelo")]
    public float extraGravity = 25f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Mejora estabilidad
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0f, v);

        // Aplicar fuerza
        rb.AddForce(move * moveForce);

        // Limitar velocidad máxima
        Vector3 horizontalVelocity =
            new Vector3(rb.velocity.x, 0, rb.velocity.z);

        if (horizontalVelocity.magnitude > maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized * maxSpeed;

            rb.velocity = new Vector3(
                horizontalVelocity.x,
                rb.velocity.y,
                horizontalVelocity.z
            );
        }

        // Fuerza extra hacia abajo
        rb.AddForce(Vector3.down * extraGravity);
    }
}