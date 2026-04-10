using UnityEngine;

public class AnimEventBridge : MonoBehaviour
{
    private PlayerController playerController;

    void Awake()
    {
        // Cerca lo script PlayerController nell'oggetto padre
        playerController = GetComponentInParent<PlayerController>();
    }

    public void StartAttack()
    {
        if (playerController != null)
            playerController.StartAttack();
    }

    public void EndAttack()
    {
        if (playerController != null)
            playerController.EndAttack();
    }

    public void TriggerAttackDamage()
    {
        if (playerController != null)
           playerController.DamageEnemy();
    }
}
