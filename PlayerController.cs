using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main; // Mengambil referensi kamera utama
        
        rb.gravityScale = 0f; 
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        // Gerak pakai WASD
        rb.MovePosition(rb.position + moveInput.normalized * moveSpeed * Time.fixedDeltaTime);

        // Rotasi menghadap Mouse
        RotateTowardsMouse();
    }

    private void RotateTowardsMouse()
    {
        // 1. Dapatkan posisi mouse di layar
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        
        // 2. Ubah posisi mouse dari koordinat layar ke koordinat dunia game
        Vector3 worldMousePosition = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, mainCamera.nearClipPlane));
        
        // 3. Hitung arah dari Player ke Mouse
        Vector2 lookDirection = (Vector2)worldMousePosition - rb.position;
        
        // 4. Hitung sudut rotasi
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        
        // 5. Terapkan rotasi
        rb.rotation = angle;
    }
}