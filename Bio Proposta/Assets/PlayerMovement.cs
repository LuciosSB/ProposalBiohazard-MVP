using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public float dashSpeed = 24f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.5f;

    private Rigidbody rb;
    private Vector3 movement;
    private bool isDashing = false;
    private bool canDash = true;

    // Referência à câmara principal do jogo
    private Camera mainCamera;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // A Unity deteta automaticamente a câmara que o jogador está a ver
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (isDashing) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // --- CÁLCULO DE MOVIMENTO RELATIVO À CÂMARA ---

        // 1. Pega a direção para onde a câmara olha (Frente) e a direita dela
        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;

        // 2. Zera o eixo Y para o personagem não tentar voar ou afundar no chão
        camForward.y = 0;
        camRight.y = 0;

        // 3. Normaliza para manter a velocidade igual em todas as direções
        camForward = camForward.normalized;
        camRight = camRight.normalized;

        // 4. Multiplica as direções da câmara pelos nossos inputs (WASD)
        movement = (camForward * moveZ + camRight * moveX).normalized;

        // --- GATILHO DO DASH ---
        if (Input.GetKeyDown(KeyCode.Space) && canDash && movement != Vector3.zero)
        {
            StartCoroutine(DashRoutine());
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            rb.MovePosition(rb.position + movement * dashSpeed * Time.fixedDeltaTime);
        }
        else
        {
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        canDash = false;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);

        canDash = true;
    }
}