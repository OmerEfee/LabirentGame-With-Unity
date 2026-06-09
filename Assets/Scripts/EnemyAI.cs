using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2.2f;
    private Transform playerTransform;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        FindPlayerTarget();
    }

    void Update()
    {
        // Eðer oyun baþýnda player henüz spawnlanmadýysa, bulana kadar aramaya devam et
        if (playerTransform == null)
        {
            FindPlayerTarget();
        }
    }

    void FixedUpdate()
    {
        if (playerTransform != null && rb != null)
        {
            // Oyuncuya doðru giden doðrultuyu hesapla
            Vector3 direction = (playerTransform.position - transform.position);
            direction.y = 0; // Havada kalma yüksekliðini bozmasýn

            if (direction.magnitude > 0.1f)
            {
                direction = direction.normalized;

                // Oyuncuya doðru bak
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(targetRotation);

                // Fizik motoruyla duvara çarparak oyuncuya doðru it
                rb.velocity = direction * speed;
            }
        }
    }

    void FindPlayerTarget()
    {
        // Tag üzerinden Player'ý bulma
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }
}