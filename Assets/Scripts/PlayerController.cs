using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;
    private Vector3 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // WASD veya Yön Tuþlarý girdileri
        float moveX = Input.GetAxis("Horizontal"); // -1 ile 1 arasý yumuþak deðer alýr
        float moveZ = Input.GetAxis("Vertical");

        // Karakterin o anki YÜZÜNÜN BAKTIÐI YÖNE göre yön vektörü oluþturuyoruz
        // Bu sayede fareyi nereye çevirirsen 'D' tuþu her zaman senin saðýna götürür
        moveDirection = (transform.forward * moveZ + transform.right * moveX).normalized;
    }

    void FixedUpdate()
    {
        // Fiziksel hýzý doðrudan uyguluyoruz, takýlma ve yön sapmasý yaþanmaz
        rb.velocity = new Vector3(moveDirection.x * moveSpeed, rb.velocity.y, moveDirection.z * moveSpeed);
    }
}