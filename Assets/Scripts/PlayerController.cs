using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Stats")]
    public int maxHealth = 100;
    public int health;
    public int coins;

    [Header("HUD")]
    public HudText hud;

    void Awake()
    {
        health = maxHealth;
        UpdateHud();
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, 0f, v).normalized;

        transform.Translate(dir * moveSpeed * Time.deltaTime, Space.World);
        if (dir != Vector3.zero)
            transform.forward = dir;

        // CONFLICT_MARKER: Default HUD title is set in HudText.cs (change there during the merge drill)
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        UpdateHud();
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(maxHealth, health + amount);
        UpdateHud();
    }

    public void AddCoin(int amount = 1)
    {
        coins += amount;
        UpdateHud();
    }

    void UpdateHud()
    {
        if (hud != null)
            hud.SetStats(health, maxHealth, coins);
    }
}
