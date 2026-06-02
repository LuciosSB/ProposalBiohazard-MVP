using System.Collections;
using UnityEngine;

public class FallingTreeQTE : MonoBehaviour
{
    [Header("Configuração do QTE")]
    public float slowMotionScale = 0.2f;
    public float readingPauseReal = 1.2f;
    public float reactionTimeReal = 3.5f;
    public int damage = 2;

    [Header("Visual da Árvore")]
    public float treeHeight = 8f;
    public float treeRadius = 0.5f;

    private GameObject treePivot;
    private bool qteResolved = false;
    private bool hasTriggered = false;
    private PlayerStats playerStats;

    void Start()
    {
        CriarArvore();

        if (FindObjectOfType<QTEPromptUI>() == null)
        {
            GameObject uiObj = new GameObject("QTE_UI");
            uiObj.AddComponent<QTEPromptUI>();
        }
    }

    // Monta a árvore com tronco (cilindro) e copa (esfera) como filhos de um pivot na base
    void CriarArvore()
    {
        treePivot = new GameObject("ArvorePivot");
        treePivot.transform.parent = transform;
        treePivot.transform.localPosition = new Vector3(5, -1, 0);

        GameObject tronco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        tronco.name = "Tronco";
        tronco.transform.parent = treePivot.transform;
        tronco.transform.localPosition = new Vector3(0, treeHeight / 2, 0);
        tronco.transform.localScale = new Vector3(treeRadius * 2, treeHeight / 2, treeRadius * 2);
        tronco.GetComponent<Renderer>().material.color = new Color(0.36f, 0.25f, 0.13f);
        Destroy(tronco.GetComponent<Collider>());

        GameObject copa = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        copa.name = "Copa";
        copa.transform.parent = treePivot.transform;
        copa.transform.localPosition = new Vector3(0, treeHeight * 0.85f, 0);
        copa.transform.localScale = new Vector3(3f, 2.5f, 3f);
        copa.GetComponent<Renderer>().material.color = new Color(0.15f, 0.4f, 0.1f);
        Destroy(copa.GetComponent<Collider>());
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasTriggered || !other.CompareTag("Player")) return;
        hasTriggered = true;
        playerStats = other.GetComponent<PlayerStats>();
        StartCoroutine(QTESequence());
    }

    // === FLUXO DO QTE ===
    // Trigger → SlowMo → Prompt → Árvore cai → Input → Feedback em câmera lenta → Volta ao normal
    IEnumerator QTESequence()
    {
        qteResolved = false;

        // Guardar valores originais para restaurar depois
        float originalTimeScale = Time.timeScale;
        float originalFixedDelta = Time.fixedDeltaTime;

        // FASE 1: Ativar slow motion (jogador sente o mundo desacelerar)
        Time.timeScale = slowMotionScale;
        Time.fixedDeltaTime = 0.02f * slowMotionScale;

        // Breve pausa para o jogador perceber que algo mudou
        yield return new WaitForSecondsRealtime(readingPauseReal * 0.4f);

        // FASE 2: Prompt aparece (UI roda em tempo real, não é afetada pelo slow-mo)
        QTEPromptUI.Mostrar("PERIGO!\nPressione [SHIFT] para Desviar\nou [F] para Bloquear!");

        // Tempo para ler o texto
        yield return new WaitForSecondsRealtime(readingPauseReal * 0.6f);

        // FASE 3: Árvore começa a cair, janela de reação aberta
        float realElapsed = 0f;

        while (realElapsed < reactionTimeReal && !qteResolved)
        {
            realElapsed += Time.unscaledDeltaTime;

            // Animação da árvore em tempo real (não é afetada pelo timeScale)
            float t = Mathf.Clamp01(realElapsed / reactionTimeReal);
            float angle = Mathf.Lerp(0, 90, t);
            treePivot.transform.localRotation = Quaternion.Euler(0, 0, angle);

            // Verificar Dash (Shift) — a ação do jogador acontece em slow-mo
            if (Input.GetKey(KeyCode.LeftShift))
            {
                qteResolved = true;
                OnDashSucesso();
            }
            // Verificar Bloqueio (F ou botão direito do mouse)
            else if (Input.GetKey(KeyCode.F) || Input.GetMouseButton(1))
            {
                qteResolved = true;
                OnBloqueioTentativa();
            }

            yield return null;
        }

        // Se o tempo esgotou sem reação
        if (!qteResolved)
            OnFalha();

        // FASE 4: Completar a queda suavemente
        yield return StartCoroutine(CompletarQueda(90f));

        // FASE 5: Pausa para o jogador apreciar o resultado em câmera lenta
        yield return new WaitForSecondsRealtime(2f);

        // FASE 6: Restaurar velocidade normal do jogo
        Time.timeScale = originalTimeScale;
        Time.fixedDeltaTime = originalFixedDelta;

        QTEPromptUI.Esconder();
    }

    // Finaliza a animação da queda suavemente até o chão
    IEnumerator CompletarQueda(float targetAngle)
    {
        Quaternion startRot = treePivot.transform.localRotation;
        Quaternion endRot = Quaternion.Euler(0, 0, targetAngle);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime * 2f;
            treePivot.transform.localRotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        treePivot.transform.localRotation = endRot;
    }

    // ===== RESULTADOS DO QTE (com feedback visual da mutação) =====

    void OnDashSucesso()
    {
        switch (playerStats.currentMutation)
        {
            case MutationStrain.Parasite:
                Debug.Log("Caeté desliza como uma sombra! A mutação Parasita amplifica a esquiva!");
                QTEPromptUI.MostrarResultado("ESQUIVA PARASITA!\nCaeté desliza como uma sombra!", Color.green);
                break;
            case MutationStrain.Brutal:
                Debug.Log("Um pulo pesado, mas suficiente! A mutação Brutal torna o dash curto.");
                QTEPromptUI.MostrarResultado("ESQUIVA BRUTAL!\nUm pulo pesado, mas eficaz!", new Color(0.7f, 0.45f, 0.2f));
                break;
            default:
                Debug.Log("Esquiva limpa! O Híbrido se move com equilíbrio.");
                QTEPromptUI.MostrarResultado("ESQUIVA HÍBRIDA!\nMovimento equilibrado!", Color.cyan);
                break;
        }
    }

    void OnBloqueioTentativa()
    {
        switch (playerStats.currentMutation)
        {
            case MutationStrain.Brutal:
                Debug.Log("Defesa Impenetrável! A casca de madeira absorve todo o impacto da árvore!");
                QTEPromptUI.MostrarResultado("BLOQUEIO IMPENETRÁVEL!\nA casca de madeira absorve tudo!", Color.cyan);
                break;

            case MutationStrain.Hybrid:
                int danoReduzido = Mathf.Max(1, damage / 2);
                Debug.Log("Bloqueio Parcial! Dano: " + danoReduzido);
                playerStats.TakeDamage(danoReduzido);
                QTEPromptUI.MostrarResultado("BLOQUEIO PARCIAL!\nImpacto reduzido! (-" + danoReduzido + " HP)", Color.yellow);
                break;

            case MutationStrain.Parasite:
                Debug.Log("A defesa do Parasita quebrou!");
                playerStats.TakeDamage(damage);
                QTEPromptUI.MostrarResultado("DEFESA QUEBRADA!\nA barreira não aguentou! (-" + damage + " HP)", new Color(1f, 0.5f, 0f));
                break;
        }
    }

    void OnFalha()
    {
        Debug.Log("QTE Falhou! A árvore atinge Caeté em cheio! Dano: " + damage);
        playerStats.TakeDamage(damage);
        QTEPromptUI.MostrarResultado("IMPACTO DIRETO!\nA árvore atingiu Caeté! (-" + damage + " HP)", Color.red);
    }
}
