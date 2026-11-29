using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Enemies/Enemy", order = 1)]
public class EnemyStats : ScriptableObject
{
    public int enemyHealth;
    public int enemyDamage;
    public int enemyPointValue;
}
