using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{

    [Header("Health Settings")]
    public int maxHealth = 3; // Modificabile dall'Inspector per ogni nemico
    private int currentHealth;

    [Header("UI")] 
    public Slider healthBar;

    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        // Prende l'Animator dal figlio (BirdAnimator)
        anim = GetComponentInChildren<Animator>();

        // Configura la barra della vita all'inizio
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        //Aggiorna visivamente la barra della vita
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        // Attiva l'animazione in cui il nemico subisce danno 
        if (anim != null) anim.SetTrigger("hurt");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (anim != null) anim.SetTrigger("die");

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }

        GetComponent<Collider2D>().enabled = false;
        GetComponent<EnemyAI>().enabled = false;
        this.enabled = false;

        Destroy(gameObject, 1.4f);
    }

    // Se il nemico tocca il Player, gli toglie una vita
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerController>().TakeDamage(1);
        }
    }
}

