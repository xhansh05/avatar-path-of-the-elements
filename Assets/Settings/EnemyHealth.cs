using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 5;

    private int currentHealth;
    private bool defeated;

    public event System.Action Defeated;
    public int CurrentHealth => currentHealth;
    public bool IsDefeated => defeated;

    private void Awake()
    {
        currentHealth = Mathf.Max(1, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (defeated || amount <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        Debug.Log($"{name} took {amount} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth == 0)
        {
            Defeat();
        }
    }

    private void Defeat()
    {
        defeated = true;
        Defeated?.Invoke();

        MixamoMeleeChaser chaser = GetComponent<MixamoMeleeChaser>();
        if (chaser != null) chaser.enabled = false;

        foreach (Collider enemyCollider in GetComponentsInChildren<Collider>())
        {
            enemyCollider.enabled = false;
        }

        Destroy(gameObject, 0.25f);
    }
}
