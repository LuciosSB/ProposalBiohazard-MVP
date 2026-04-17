using System.Collections;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public GameObject attackHitbox;
    public float attackDuration = 0.2f;
    public float attackCooldown = 0.5f;

    private bool isAttacking = false;
    public bool isBlocking = false;

    private Renderer rend;
    private Color originalColor;

    void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void Update()
    {
        if (Input.GetMouseButton(1) || Input.GetKey(KeyCode.E))
        {
            isBlocking = true;
            rend.material.color = Color.blue;
            return;
        }
        else if (isBlocking)
        {
            isBlocking = false;
            rend.material.color = originalColor;
        }

        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F)) && !isAttacking && !isBlocking)
        {
            Debug.Log("Pancada!");
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        attackHitbox.SetActive(true);

        yield return new WaitForSeconds(attackDuration);

        attackHitbox.SetActive(false);

        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }
}