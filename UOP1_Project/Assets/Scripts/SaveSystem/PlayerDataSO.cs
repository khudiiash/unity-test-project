using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Game/Player Data")]
public class PlayerDataSO : ScriptableObject
{
    public int currentHealth;
    public int maxHealth;
    public Vector3 lastPosition;
    public int level;
    public int experience;
}
