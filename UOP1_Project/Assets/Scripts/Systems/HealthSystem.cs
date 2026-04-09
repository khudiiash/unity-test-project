using System;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int _currentHealth;

    private void Awake()
    {
        _currentHealth = maxHealth;

        GameEventBus.Subscribe("Damage", OnDamage);
        GameEventBus.Subscribe("Heal", OnHeal);
    }

    private void OnDamage(EventArgs args)
    {
        var dmg = args as DamageEventArgs;
        if (dmg == null || dmg.Target != gameObject) return;

        _currentHealth -= dmg.Amount;

        if (_currentHealth <= 0)
        {
            Die(dmg.Source);
        }
    }

    private void OnHeal(EventArgs args)
    {
        if (!gameObject.activeInHierarchy) return;

        var heal = args as HealEventArgs;
        if (heal == null || heal.Target != gameObject) return;

        _currentHealth = Mathf.Min(_currentHealth + heal.Amount, maxHealth);
    }

    private void Die(GameObject killer)
    {
        GameEventBus.Raise("Death", new DeathEventArgs
        {
            Deceased = gameObject,
            Killer = killer
        });

        Destroy(gameObject);
    }
}

public class HealEventArgs : EventArgs
{
    public GameObject Target;
    public int Amount;
}
