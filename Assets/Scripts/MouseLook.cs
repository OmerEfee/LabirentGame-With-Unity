using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Hassasiyet ve Yumuþatma")]
    public float mouseSensitivity = 3f; // Deðeri çok yüksek tutmuyoruz
    public float smoothing = 2f;        // Yumuþatma þiddeti (Yüksek olmasý daha akýcý yapar)

    public Transform playerBody;

    private float xRotation = 0f;
    private Vector2 currentMouseLook;
    private Vector2 appliedMouseDelta;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Temel fare hareketlerini al
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        // Fare hareketini yumuþatarak uygula (Akýcýlýk saðlayan kýsým)
        currentMouseLook.x = Mathf.Lerp(currentMouseLook.x, mouseX, 1f / smoothing);
        currentMouseLook.y = Mathf.Lerp(currentMouseLook.y, mouseY, 1f / smoothing);

        // Yukarý - Aþaðý bakýþ sýnýrlandýrmasý
        xRotation -= currentMouseLook.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Kamerayý sadece yukarý aþaðý eð
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Karakter gövdesini saða sola döndür
        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * currentMouseLook.x);
        }
    }
}