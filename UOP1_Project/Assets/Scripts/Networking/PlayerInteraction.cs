using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class PlayerInteraction : NetworkBehaviour
{
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1f;

    public List<string> inventory = new List<string>();

    private float _lastAttackTime;

    private void OnTriggerEnter(Collider other)
    {
        var otherPlayer = other.GetComponent<PlayerInteraction>();

        if (otherPlayer != null)
        {
            Debug.Log($"Player {NetworkObjectId} can interact with {otherPlayer.NetworkObjectId}");
        }
    }

    public void InitiateTrade(PlayerInteraction otherPlayer, string itemId)
    {
        float distance = Vector3.Distance(transform.position, otherPlayer.transform.position);
        if (distance > interactionRange)
        {
            Debug.Log("Too far to trade");
            return;
        }

        ExecuteTrade(otherPlayer, itemId);
    }

    private void ExecuteTrade(PlayerInteraction otherPlayer, string itemId)
    {
        if (inventory.Contains(itemId))
        {
            inventory.Remove(itemId);
            otherPlayer.inventory.Add(itemId);

            NotifyTradeClientRpc(NetworkObjectId, otherPlayer.NetworkObjectId, itemId);
        }
    }

    [ClientRpc]
    private void NotifyTradeClientRpc(ulong fromId, ulong toId, string itemId)
    {
        Debug.Log($"Trade: {fromId} gave {itemId} to {toId}");
    }

    public void Attack(PlayerInteraction target)
    {
        if (Time.time - _lastAttackTime < attackCooldown) return;

        float distance = Vector3.Distance(transform.position, target.transform.position);
        if (distance > attackRange) return;

        _lastAttackTime = Time.time;

        ApplyDamageClientRpc(target.NetworkObjectId, attackDamage);
    }

    [ClientRpc]
    private void ApplyDamageClientRpc(ulong targetId, int damage)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(
            targetId, out NetworkObject targetObj))
        {
            var health = targetObj.GetComponent<HealthComponent>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }
    }
}
