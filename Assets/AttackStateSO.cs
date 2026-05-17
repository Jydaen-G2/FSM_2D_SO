using UnityEngine;

[CreateAssetMenu(menuName = "FSM/Attack")]
public class AttackStateSO : StateSO
{
    public StateSO chaseState; // Kalau player mulai menjauh

    public override void Enter(EnemyController enemy)
    {
        Debug.Log("Memasuki state: Attack");
    }

    public override void Execute(EnemyController enemy)
    {
        Debug.Log("Menyerang Player!");

        // Cek apakah player sudah di luar jangkauan serang
        if (enemy.DistanceToPlayer() > enemy.attackRange)
        {
            enemy.ChangeState(chaseState); // Kejar lagi
        }
    }

    public override void Exit(EnemyController enemy) { }
}