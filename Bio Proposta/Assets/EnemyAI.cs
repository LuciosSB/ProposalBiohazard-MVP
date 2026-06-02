using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform playerTarget;
    private PlayerStats playerStats; // Acesso à ficha do Caeté
    
    public float attackRange = 2f; 
    public int attackDamage = 1;
    public float attackCooldown = 1.5f; // Espera 1.5s entre os ataques
    
    private bool canAttack = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
            playerStats = playerObj.GetComponent<PlayerStats>();
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer > attackRange)
        {
            // Liberta o agente para andar
            agent.isStopped = false;
            agent.SetDestination(playerTarget.position);
        }
        else
        {
            // Para o agente e ataca
            agent.isStopped = true;
            if (canAttack)
            {
                StartCoroutine(AttackRoutine());
            }
        }
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;
        
        // Causa o dano
        if (playerStats != null)
        {
            Debug.Log("O Inimigo atacou!");
            playerStats.TakeDamage(attackDamage);
        }

        // Fica parado a recuperar o fôlego
        yield return new WaitForSeconds(attackCooldown);
        
        canAttack = true;
    }
}