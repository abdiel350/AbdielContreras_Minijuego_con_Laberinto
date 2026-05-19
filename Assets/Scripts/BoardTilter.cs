using UnityEngine;

public class BoardTilter : MonoBehaviour
{
    [Header("Configuración")]
    public float sensitivity = 18f;
    public float maxTilt = 12f;
    public float smoothSpeed = 8f;

    private float targetTiltX;
    private float targetTiltZ;

    void Start()
    {
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
    }

    // =========================================
    // INPUT
    // =========================================
    void Update()
    {
        float multiplier = 1f;

        if (GameManager.instance != null)
        {
            multiplier = 1f + (GameManager.instance.currentLevel * 0.15f);
        }

        float dynamicSens = sensitivity * multiplier;

        // =========================================
        // MÓVIL
        // =========================================
        if (Application.isMobilePlatform && SystemInfo.supportsGyroscope)
        {
            Vector3 gravity = Input.gyro.gravity;

            targetTiltX = gravity.y * dynamicSens;

            targetTiltZ = -gravity.x * dynamicSens * 2f;
        }

        // =========================================
        // PC
        // =========================================
        else
        {
            float h = Input.GetAxisRaw("Horizontal");
            Debug.Log("Horizontal: " + h);
            float v = Input.GetAxisRaw("Vertical");

            targetTiltX = v * dynamicSens;

            // MUCHÍSIMA MÁS FUERZA LATERAL
            targetTiltZ = -h * dynamicSens * 2f;
        }

        targetTiltX =
            Mathf.Clamp(targetTiltX, -maxTilt, maxTilt);

        targetTiltZ =
            Mathf.Clamp(targetTiltZ, -maxTilt, maxTilt);
    }

    // =========================================
    // FÍSICA
    // =========================================
    void FixedUpdate()
    {
          Debug.Log("ROTANDO: " + gameObject.name);

        Quaternion targetRotation =
            Quaternion.Euler(targetTiltX, 0, targetTiltZ);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.fixedDeltaTime * smoothSpeed
        );
    }
}