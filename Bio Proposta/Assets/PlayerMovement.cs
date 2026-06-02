using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;
    public float baseDashSpeed = 24f; // Velocidade base do dash
    public float dashDuration = 0.2f;
    public float dashCooldown = 0.5f;
    public float dashEnergyCost = 20f; // Quanto custa cada dash

    private Rigidbody rb;
    private Vector3 movement;
    private bool isDashing = false;
    private bool canDash = true;

    public bool IsDashing => isDashing;

    private Camera mainCamera;
    
    // A nossa ligação com a Ficha de RPG!
    private PlayerStats stats; 

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        mainCamera = Camera.main;
        
        // O script procura o PlayerStats que está no próprio Bean
        stats = GetComponent<PlayerStats>(); 
    }

    void Update()
    {
        if (isDashing) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 camForward = mainCamera.transform.forward;
        Vector3 camRight = mainCamera.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward = camForward.normalized;
        camRight = camRight.normalized;

        movement = (camForward * moveZ + camRight * moveX).normalized;

        // --- GATILHO DO DASH ---
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && movement != Vector3.zero)
        {
            // Pede para o PlayerStats gastar a energia. Se der certo (true), ele faz o dash!
            if (stats.UseEnergy(dashEnergyCost))
            {
                StartCoroutine(DashRoutine());
            }
            else
            {
                Debug.Log("Sem energia Simbiótica para o Dash!");
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing)
        {
            // Ele pega o multiplicador: Ladino (1.5x) vai longe, Tanque (0.4x) não sai quase do lugar.
            float currentDashSpeed = baseDashSpeed * stats.GetDashSpeedMultiplier();
            rb.MovePosition(rb.position + movement * currentDashSpeed * Time.fixedDeltaTime);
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